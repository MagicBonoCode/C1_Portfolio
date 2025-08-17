using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static Define;

public class TitleScene : BaseScene
{
    private int _count = 0;
    private int _totalcount = 0;

	private void OnGUI()
	{
		GUIStyle style = new GUIStyle();
		style.fontSize = 60;
		style.alignment = TextAnchor.MiddleCenter;
		style.normal.textColor = Color.white;

		float screenWidth = Screen.width;
		float screenHeight = Screen.height;

		GUI.Label(new Rect(0, screenHeight / 2 - 300, screenWidth, 20), $"어드레셔블 로드 {_count}/{_totalcount}", style);
	}

	protected override void Awake()
    {
        base.Awake();

        SceneType = EScene.Title;
        Managers.Scene.SetCurrentScene(this);

        // Resource Load
        Managers.Resource.LoadAllAsync<Object>("Preload", (key, count, totalcout) =>
        {
			_count = count;
			_totalcount = totalcout;

			if (count == totalcout)
            {
				Object eventSystem = FindAnyObjectByType(typeof(EventSystem));
                if (eventSystem == null)
                {
                    eventSystem = Managers.Resource.Instantiate("EventSystem");
                    eventSystem.name = "EventSystem";
                    DontDestroyOnLoad(eventSystem);
                }

				// Ads
				Managers.Ads.Init(() =>
				{
					
				});

				// Shop
				Managers.Shop.Init();

				// Backend
				Managers.Backend.Init(() =>
				{
					OnBackendInitSuccess();
				});
			}
		});
    }

    private void OnBackendInitSuccess()
    {
        Managers.Sound.Init();

		// UI
		UI_TitleScene sceneUI = Managers.UI.ShowSceneUI<UI_TitleScene>();
        sceneUI.SetInfo();
    }

    public override void Clear()
    {
    }
}
