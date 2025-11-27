class SistemaUI
{

    public void UIItem(object sender, ItemEventArgs e)
    {
        Console.WriteLine($"UI: Novo item coletado — {e.ItemPego.Tipo} ({e.ItemPego.Raridade})");
    }

}