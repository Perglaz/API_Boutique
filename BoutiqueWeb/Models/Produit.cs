class Produit
{
    int Id {get;set;}
    string Nom {get;set;} =null!; 
    double Prix {get;set;}
    TypeProduit Type {get;set;} // mobilier, bureautique ou électronique


}