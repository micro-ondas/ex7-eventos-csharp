class ItemEventArgs : EventArgs
{
    public Item ItemPego { get; }

    public DateTime HorarioColeta { get; }

    public ItemEventArgs(Item item)
    {
        ItemPego = item;
        HorarioColeta = DateTime.Now;
    }
}