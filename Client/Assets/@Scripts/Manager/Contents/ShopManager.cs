using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Security;
using static Define;

public class ShopManager : IDetailedStoreListener
{
	public void Init()
	{
		InitUnityServices();
		InitIAP();
	}

	private void InitUnityServices()
	{
		if (UnityServices.State != ServicesInitializationState.Initialized)
		{
			var options = new InitializationOptions().SetEnvironmentName("production");

			UnityServices.InitializeAsync(options).ContinueWith(task =>
			{
				if (task.IsCompletedSuccessfully)
				{
					Debug.Log("Unity Gaming Services Initialized");
				}
				else
				{
					Debug.LogError($"Unity Gaming Services Initialization Failed: {task.Exception}");
				}
			});
		}
	}

	public void Purchase(int id)
	{
		ShopData shopData = Managers.Backend.Chart.ShopChart.ShopDataDict[id];
		switch (shopData.ShopType)
		{
			case EShopType.InApp:
				PurchaseIAPProduct(shopData.InAppID);
				break;
			case EShopType.AD:
				Managers.Ads.ShowDailyFreeGemRewardedAd(() =>
				{
					Managers.Backend.GameData.Currency.AddAmount(ECurrency.Diamond, 1100);
				});
				break;
			case EShopType.Skill:
				if (Managers.Backend.GameData.Currency.CurrencyDict[ECurrency.Diamond] >= 1100)
				{
					Managers.Game.HandleDrawSkill();
					Managers.Backend.GameData.Currency.RemoveAmount(ECurrency.Diamond, 1100);
				}
				break;
			case EShopType.Buddy:
				if (Managers.Backend.GameData.Currency.CurrencyDict[ECurrency.Diamond] >= 1100)
				{
					Managers.Game.HandleDrawBuddy();
					Managers.Backend.GameData.Currency.RemoveAmount(ECurrency.Diamond, 1100);
				}
				break;

			default:
				break;
		}
	}

	#region IAP

	private IStoreController _controller;
	private IExtensionProvider _extensions;
	private bool _isIAPProgress;
	private string _productID;

	private void InitIAP()
	{
		var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
		builder.AddProduct("diamond_11000", ProductType.Consumable,
				new IDs()
				{
					{ "diamond_11000", GooglePlay.Name },
				});

		UnityPurchasing.Initialize(this, builder);
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		Debug.Log("IAP Initialized");

		for (int i = 0; i < controller.products.all.Length; i++)
		{
			Product product = controller.products.all[i];
			Debug.Log(product.definition.id + " " + product.metadata.localizedPriceString);
		}

		_controller = controller;
		_extensions = extensions;
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		Debug.LogError($"IAP Initialize Failed. Error : {error}");
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
		Debug.LogError($"IAP Initialize Failed. Error : {error} Message : {message}");
	}

	public void PurchaseIAPProduct(string productID)
	{
		if (_isIAPProgress)
		{
			Debug.Log("IAP Progressing");
			return;
		}

		_isIAPProgress = true;
		_productID = productID;
		Product product = _controller.products.WithID(productID);
		if (product != null && product.availableToPurchase)
		{
			_controller.InitiatePurchase(product);
		}
		else
		{
			Debug.Log("IAP Product Not Available");
			_isIAPProgress = false;
		}
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs purchaseEvent)
	{
		var purchasedProductId = purchaseEvent.purchasedProduct.definition.id;
		var purchasedReceipt = purchaseEvent.purchasedProduct.receipt;

		Debug.Log($"Purchase approved. ProductId: {purchasedProductId} Receipt:{purchasedReceipt}");

		if (purchasedProductId == _productID)
		{
			foreach (ShopData data in Managers.Backend.Chart.ShopChart.InAppShopDataDict.Values)
			{
				if (data.InAppID == purchasedProductId)
				{
					Managers.Backend.GameData.Currency.AddAmount(ECurrency.Diamond, data.RewardValue);
					break;
				}
			}
		}

		_isIAPProgress = false;
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
	{
		Debug.Log($"IAP Purchase Failed. Product : {product.definition.id} Description : {failureDescription}");

		_isIAPProgress = false;
		_productID = string.Empty;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		Debug.Log($"IAP Purchase Failed. Product : {product.definition.id} Reason : {failureReason}");

		_isIAPProgress = false;
		_productID = string.Empty;
	}

	#endregion
}
