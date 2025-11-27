
internal class Program
{
    private static void Main(string[] args)
    {
        Console.Clear();
        var j = new Jogador();
        var l = new SistemaLog();
        var s = new SistemaSom();
        var u = new SistemaUI();


        var i1 = new Item("espada de fogo", "espada", "Lendaria");
        var i2 = new Item("cajado antigo", "cajado", "incomum");
        var i3 = new Item("poção de cura", "poção", "comum");

        j.ItemColetado += s.SomItem;
        j.ItemColetado += u.UIItem;
        j.ItemColetado += l.LogItem;


        j.ColetarItem(i1);
        Thread.Sleep(1000);
        j.ColetarItem(i2);
        Thread.Sleep(1000);
        j.ColetarItem(i3);
    }
}