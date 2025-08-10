
namespace PatronDecorator
{
    class Programa
    {
        public static void Main(string[] args)
        {
            BebidaComponent cafe = new CafeSoluble();
            cafe = new Leche(cafe);
            cafe = new Azucar(cafe);

            BebidaComponent frappe = new Frappe();
            frappe = new Canela(frappe);
            frappe = new Leche(frappe);

            BebidaComponent expresso = new CafeExpresso();
            expresso = new Azucar(expresso);
            
            BebidaComponent decaf =  new CafeDescafeinado();
            decaf = new Azucar(decaf);
            decaf = new Leche(decaf);
            decaf = new Crema(decaf);

            BebidaComponent te = new TeTradicional();
            te = new Leche(te);
            te = new Endulzante(te);

            Console.WriteLine($"Producto: {cafe.Descripcion} tiene un costo de: ${cafe.Costo}");
            Console.WriteLine($"Producto: {frappe.Descripcion} tiene un costo de : ${frappe.Costo}");
            Console.WriteLine($"Producto: {expresso.Descripcion} tiene un costo de: ${expresso.Costo}");
            Console.WriteLine($"Producto: {decaf.Descripcion} tiene un costo de: ${decaf.Costo}");
            Console.WriteLine($"Producto: {te.Descripcion} tiene un costo de: ${te.Costo}");
            Console.ReadKey();
        }
    }
}