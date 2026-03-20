using system;

public class contador{

    private int valor;

    public contador()
    {
        valor = 0;
    }

    public int incrementar()
    {
        valor++;
        return valor;
    }
    
    public int decrementar()
    {
        valor--;
        return valor;
    }

    class program{
        static void Main(string[]args){
            contador contador = new contador();

            console.WriteLine(contador.incrementar());
            console.WriteLine(contador.decrementar());
        }
    }







}