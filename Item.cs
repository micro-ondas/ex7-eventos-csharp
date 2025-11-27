class Item
{
    public string Nome { get; }
    public string Tipo { get; }
    public string Raridade { get; }

    public Item(string nome, string tipo, string raridade)
    {
        Nome = nome;
        Tipo = tipo;
        Raridade = raridade;
    }

}