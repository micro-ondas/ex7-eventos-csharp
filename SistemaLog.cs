class SistemaLog
{
    public void LogItem(object sender, ItemEventArgs e)
    {
        Console.WriteLine($"[LOG] O Jogador pegou um/uma {e.ItemPego.Nome} {e.ItemPego.Raridade} as {e.HorarioColeta}");
        Console.WriteLine("");
    }
}