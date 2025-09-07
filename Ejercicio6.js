const matriz = [
    [1, 3, 4],
    [9, 6, 7],
    [5, 8, 2]
];

// Recorrido por Renglones
console.log("El recorrido del arreglo por RENGLONES es:");
for (let r = 0; r < 3; r++) {
    for (let c = 0; c < 3; c++) {
        process.stdout.write(matriz[r][c] + " ");
    }
}
console.log(); // Salto de línea

console.log(""); // Línea en blanco para separar

// Recorrido por Columnas
console.log("El recorrido del arreglo por COLUMNAS es:");
for (let c = 0; c < 3; c++) {
    for (let r = 0; r < 3; r++) {
        process.stdout.write(matriz[r][c] + " ");
    }
}
console.log(); 