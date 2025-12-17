public class PanierParUser
{
    public Guid Id { get; set; }
    public string UserID { get; set; }
    public Guid ProduitId { get; set; }
    public Produit Produit { get; set; }
}
