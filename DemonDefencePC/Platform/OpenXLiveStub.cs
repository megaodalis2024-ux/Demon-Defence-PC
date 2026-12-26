// Sustituto vacio de OpenXLive (servicio online de Windows Phone ya cerrado).
// Solo existe para que el codigo original compile: XLivePayment.IsValid es
// siempre false, asi que la tienda de pago real nunca se activa.
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace OpenXLive
{
    public class AsyncResultInfo
    {
        public bool ReturnValue;
        public object Tag;
        public string ErrorMessage = "Offline";
        public int ErrorCode;
    }

    public class AsyncEventArgs : EventArgs
    {
        public AsyncResultInfo Result = new AsyncResultInfo();
    }

    public delegate void AsyncEventHandler(object sender, AsyncEventArgs e);

    public class Player { public bool IsAnonymous => true; }

    public class GameSession
    {
        public event AsyncEventHandler CreateSessionCompleted;
        public Player CurrentPlayer => null;
        public void Open() { CreateSessionCompleted?.Invoke(this, new AsyncEventArgs()); }
    }

    public static class XLiveGameManager
    {
        public static GameSession CurrentSession => null;
        public static GameSession CreateSession(string key) => new GameSession();
    }
}

namespace OpenXLive.Features { }
namespace OpenXLive.Form { }

namespace OpenXLive.Forms
{
    public enum MessageBoxButtons { OK, OKCancel }
    public enum DialogResult { OK, Cancel }

    public static class MessageBox
    {
        public static void Show(string text, string caption) { }
        public static void Show(string text, string caption, MessageBoxButtons buttons, Action<DialogResult> callback)
        {
            callback?.Invoke(DialogResult.Cancel);
        }
    }

    public class XLiveFormFactory
    {
        public static XLiveFormFactory Factory { get; } = new XLiveFormFactory();
        public void ShowLoginPage() { }
    }
}

namespace OpenXLive.Payment
{
    public enum PaymentType { Anonymous, RegistedUser }

    public class ProductInfo { public string Tag = ""; }

    public class Product
    {
        public string ProductId = "";
        public string Tag = "";
    }

    public class Currency { public string Name = ""; }

    public class DepositLevel { public int From; public int To; }

    public class PaymentProvider
    {
        public string Name = "";
        public bool IsNeedPhoneNumber;
        public IList<DepositLevel> SupportedDepositLevels = new List<DepositLevel>();
    }

    public class Asset
    {
        public ProductInfo ProductInfo = new ProductInfo();
        public void Use(OpenXLive.AsyncEventHandler callback) { }
    }

    public class Customer { public IList<Asset> Assets = new List<Asset>(); }

    public class Market
    {
        public IList<Product> ActiveProducts = new List<Product>();
        public void GetAcitveProducts(OpenXLive.AsyncEventHandler callback) { }
    }

    public class PaymentService
    {
        public Customer Customer = new Customer();
        public Market Market = new Market();
        public IList<Currency> Currencies = new List<Currency>();
        public IList<PaymentProvider> PaymentProviders = new List<PaymentProvider>();
        public PaymentType Type = PaymentType.Anonymous;
        public void GetCustomerInfo(OpenXLive.AsyncEventHandler callback) { }
    }

    public static class XLivePayment
    {
        public static bool IsValid => false;
        public static bool IsInitialized => false;
        public static PaymentService CurrentService { get; } = new PaymentService();
        public static void Initialize(string id, string key, OpenXLive.AsyncEventHandler callback) { }
    }

    public class BasketItem { public BasketItem(Product p, int count) { } }
    public class MiniBasket { public MiniBasket(BasketItem item) { } }

    public class Behavior { public virtual void Execute() { } }
    public class VerifyCodeBehavior : Behavior
    {
        public void Execute(string code, OpenXLive.AsyncEventHandler callback) { }
    }

    public class Manifest
    {
        public Behavior RedirectBehavior;
        public Behavior SmsComposeBehavior;
        public Behavior PhoneCallBehavior;
        public VerifyCodeBehavior VerifyCodeBehavior;
    }

    public class InstantPayment
    {
        public Manifest Manifest = new Manifest();
        public InstantPayment(MiniBasket basket, PaymentProvider provider) { }
        public void PlaceOrder(OpenXLive.AsyncEventHandler callback) { }
        public void PlaceOrder(string phone, OpenXLive.AsyncEventHandler callback) { }
    }
}
