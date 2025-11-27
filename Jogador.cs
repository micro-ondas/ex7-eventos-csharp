class Jogador
{
    public string Nome { get; }

    public List<Item> items;

    public event EventHandler<ItemEventArgs> ItemColetado;

    public Jogador()
    {
        items = new List<Item>();
    }
    public void ColetarItem(Item item)
    {
        items.Add(item);
        Console.WriteLine($"Jogador coletou {item.Nome}");
        ItemColetado?.Invoke(this, new ItemEventArgs(item));

    }
}