namespace ShopFlow.Contracts;

/// <summary>
/// Canonical route templates shared by every service so the gateway,
/// the services and the frontend never drift on URL shapes.
/// </summary>
public static class ApiRoutes
{
    public static class Catalog
    {
        public const string Base = "/api/products";
        public const string GetAll = Base;
        public const string GetById = Base + "/{id}";
        public const string GetBySku = Base + "/sku/{sku}";
    }

    public static class Orders
    {
        public const string Base = "/api/orders";
        public const string GetAll = Base;
        public const string GetById = Base + "/{id}";
        public const string Create = Base;
        public const string Confirm = Base + "/{id}/confirm";
    }

    public static class Gateway
    {
        // The frontend only ever talks to the gateway.
        public const string Products = "/gateway/products";
        public const string Orders = "/gateway/orders";
    }
}
