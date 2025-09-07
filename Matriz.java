public class Matriz {
    public static void main(String[] args) {
        // En Java, los arreglos 2D se declaran con doble corchete [][]
        int[][] matriz = {
            {1, 3, 4},
            {9, 6, 7},
            {5, 8, 2}
        };

        // Recorrido por Renglones
        System.out.println("El recorrido del arreglo por RENGLONES es:");
        for (int r = 0; r < 3; r++) {
            for (int c = 0; c < 3; c++) {
                
                System.out.print(matriz[r][c] + " ");
            }
        }
        // System.out.println imprime un salto de línea
        System.out.println();

        System.out.println(); 

        // Recorrido por Columnas
        System.out.println("El recorrido del arreglo por COLUMNAS es:");
        for (int c = 0; c < 3; c++) {
            for (int r = 0; r < 3; r++) {
                System.out.print(matriz[r][c] + " ");
            }
        }
        System.out.println();
    }
}