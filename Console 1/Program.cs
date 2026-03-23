using System;

namespace BinarySearchTreeApp
{
    // ─────────────────────────────────────────────
    //  Clase Nodo
    // ─────────────────────────────────────────────
    class Nodo
    {
        public int Valor;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    // ─────────────────────────────────────────────
    //  Clase Árbol Binario de Búsqueda
    // ─────────────────────────────────────────────
    class ArbolBST
    {
        private Nodo raiz;

        public ArbolBST() => raiz = null;

        // ── Insertar ──────────────────────────────
        public void Insertar(int valor)
        {
            raiz = InsertarRec(raiz, valor);
        }

        private Nodo InsertarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return new Nodo(valor);
            if (valor < nodo.Valor)
                nodo.Izquierdo = InsertarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = InsertarRec(nodo.Derecho, valor);
            else
                Console.WriteLine($"  [!] El valor {valor} ya existe en el árbol.");
            return nodo;
        }

        // ── Buscar ────────────────────────────────
        public bool Buscar(int valor) => BuscarRec(raiz, valor);

        private bool BuscarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return false;
            if (valor == nodo.Valor) return true;
            return valor < nodo.Valor
                ? BuscarRec(nodo.Izquierdo, valor)
                : BuscarRec(nodo.Derecho, valor);
        }

        // ── Eliminar ──────────────────────────────
        public void Eliminar(int valor)
        {
            if (!Buscar(valor))
            {
                Console.WriteLine($"  [!] El valor {valor} no existe en el árbol.");
                return;
            }
            raiz = EliminarRec(raiz, valor);
            Console.WriteLine($"  [✓] Valor {valor} eliminado correctamente.");
        }

        private Nodo EliminarRec(Nodo nodo, int valor)
        {
            if (nodo == null) return null;

            if (valor < nodo.Valor)
                nodo.Izquierdo = EliminarRec(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = EliminarRec(nodo.Derecho, valor);
            else
            {
                // Sin hijo izquierdo
                if (nodo.Izquierdo == null) return nodo.Derecho;
                // Sin hijo derecho
                if (nodo.Derecho == null) return nodo.Izquierdo;
                // Dos hijos: sucesor en inorden (mínimo del subárbol derecho)
                int sucesor = MinimoValor(nodo.Derecho);
                nodo.Valor = sucesor;
                nodo.Derecho = EliminarRec(nodo.Derecho, sucesor);
            }
            return nodo;
        }

        // ── Recorridos ────────────────────────────
        public void Preorden()
        {
            Console.Write("  Preorden  (Raíz-Izq-Der): ");
            PreordenRec(raiz);
            Console.WriteLine();
        }

        private void PreordenRec(Nodo nodo)
        {
            if (nodo == null) return;
            Console.Write($"{nodo.Valor} ");
            PreordenRec(nodo.Izquierdo);
            PreordenRec(nodo.Derecho);
        }

        public void Inorden()
        {
            Console.Write("  Inorden   (Izq-Raíz-Der): ");
            InordenRec(raiz);
            Console.WriteLine();
        }

        private void InordenRec(Nodo nodo)
        {
            if (nodo == null) return;
            InordenRec(nodo.Izquierdo);
            Console.Write($"{nodo.Valor} ");
            InordenRec(nodo.Derecho);
        }

        public void Postorden()
        {
            Console.Write("  Postorden (Izq-Der-Raíz): ");
            PostordenRec(raiz);
            Console.WriteLine();
        }

        private void PostordenRec(Nodo nodo)
        {
            if (nodo == null) return;
            PostordenRec(nodo.Izquierdo);
            PostordenRec(nodo.Derecho);
            Console.Write($"{nodo.Valor} ");
        }

        // ── Mínimo y Máximo ───────────────────────
        private int MinimoValor(Nodo nodo)
        {
            while (nodo.Izquierdo != null) nodo = nodo.Izquierdo;
            return nodo.Valor;
        }

        public void MostrarMinimo()
        {
            if (raiz == null) { Console.WriteLine("  [!] El árbol está vacío."); return; }
            Console.WriteLine($"  Valor mínimo: {MinimoValor(raiz)}");
        }

        public void MostrarMaximo()
        {
            if (raiz == null) { Console.WriteLine("  [!] El árbol está vacío."); return; }
            Nodo nodo = raiz;
            while (nodo.Derecho != null) nodo = nodo.Derecho;
            Console.WriteLine($"  Valor máximo: {nodo.Valor}");
        }

        // ── Altura ────────────────────────────────
        public void MostrarAltura()
        {
            Console.WriteLine($"  Altura del árbol: {AlturaRec(raiz)}");
        }

        private int AlturaRec(Nodo nodo)
        {
            if (nodo == null) return 0;
            int izq = AlturaRec(nodo.Izquierdo);
            int der = AlturaRec(nodo.Derecho);
            return 1 + Math.Max(izq, der);
        }

        // ── Limpiar ───────────────────────────────
        public void Limpiar()
        {
            raiz = null;
            Console.WriteLine("  [✓] Árbol limpiado correctamente.");
        }

        public bool EstaVacio() => raiz == null;
    }

    // ─────────────────────────────────────────────
    //  Programa Principal – Menú Interactivo
    // ─────────────────────────────────────────────
    class Program
    {
        static ArbolBST arbol = new ArbolBST();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool salir = false;

            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1": Insertar(); break;
                    case "2": Buscar(); break;
                    case "3": Eliminar(); break;
                    case "4": MostrarRecorridos(); break;
                    case "5": MostrarEstadisticas(); break;
                    case "6": Limpiar(); break;
                    case "7": salir = true; Console.WriteLine("  ¡Hasta luego!\n"); break;
                    default: Console.WriteLine("  [!] Opción no válida.\n"); break;
                }
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║   Árbol Binario de Búsqueda (BST)   ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  1. Insertar valor                   ║");
            Console.WriteLine("║  2. Buscar valor                     ║");
            Console.WriteLine("║  3. Eliminar valor                   ║");
            Console.WriteLine("║  4. Mostrar recorridos               ║");
            Console.WriteLine("║  5. Mínimo, máximo y altura          ║");
            Console.WriteLine("║  6. Limpiar árbol                    ║");
            Console.WriteLine("║  7. Salir                            ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("  Seleccione una opción: ");
        }

        static void Insertar()
        {
            Console.Write("  Ingrese el valor a insertar: ");
            if (int.TryParse(Console.ReadLine(), out int val))
            {
                arbol.Insertar(val);
                Console.WriteLine($"  [✓] Valor {val} insertado.\n");
            }
            else Console.WriteLine("  [!] Valor inválido.\n");
        }

        static void Buscar()
        {
            Console.Write("  Ingrese el valor a buscar: ");
            if (int.TryParse(Console.ReadLine(), out int val))
            {
                bool encontrado = arbol.Buscar(val);
                Console.WriteLine(encontrado
                    ? $"  [✓] El valor {val} SÍ existe en el árbol.\n"
                    : $"  [✗] El valor {val} NO existe en el árbol.\n");
            }
            else Console.WriteLine("  [!] Valor inválido.\n");
        }

        static void Eliminar()
        {
            Console.Write("  Ingrese el valor a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int val))
            {
                arbol.Eliminar(val);
                Console.WriteLine();
            }
            else Console.WriteLine("  [!] Valor inválido.\n");
        }

        static void MostrarRecorridos()
        {
            if (arbol.EstaVacio()) { Console.WriteLine("  [!] El árbol está vacío.\n"); return; }
            Console.WriteLine("  ── Recorridos del Árbol ──");
            arbol.Preorden();
            arbol.Inorden();
            arbol.Postorden();
            Console.WriteLine();
        }

        static void MostrarEstadisticas()
        {
            if (arbol.EstaVacio()) { Console.WriteLine("  [!] El árbol está vacío.\n"); return; }
            Console.WriteLine("  ── Estadísticas del Árbol ──");
            arbol.MostrarMinimo();
            arbol.MostrarMaximo();
            arbol.MostrarAltura();
            Console.WriteLine();
        }

        static void Limpiar()
        {
            Console.Write("  ¿Está seguro? (s/n): ");
            if (Console.ReadLine()?.Trim().ToLower() == "s")
                arbol.Limpiar();
            Console.WriteLine();
        }
    }
}