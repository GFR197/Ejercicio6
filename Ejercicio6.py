matriz = [
    [1, 3, 4],
    [9, 6, 7],
    [5, 8, 2]
]

# Recorrido por Renglones
print("El recorrido del arreglo por RENGLONES es:")
for r in range(3):
    for c in range(3):
        print(matriz[r][c], end=" ")
print()

print() # Línea en blanco para separar

# Recorrido por Columnas
print("El recorrido del arreglo por COLUMNAS es:")
for c in range(3):
    for r in range(3):
        print(matriz[r][c], end=" ")
print()