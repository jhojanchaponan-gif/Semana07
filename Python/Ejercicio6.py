ana = 0
carlos = 0
lucia = 0
nulos = 0

while True:

    print("\n--- SISTEMA DE VOTACIÓN ---")
    print("1. Ana Torres")
    print("2. Carlos Mendoza")
    print("3. Lucía Paredes")
    print("0. Cerrar votación")

    voto = int(input("Ingrese su voto: "))

    if voto == 1:
        ana += 1

    elif voto == 2:
        carlos += 1

    elif voto == 3:
        lucia += 1

    elif voto == 0:
        break

    else:
        nulos += 1

total = ana + carlos + lucia + nulos

print("\n--- RESULTADOS ---")
print(f"Ana Torres: {ana}")
print(f"Carlos Mendoza: {carlos}")
print(f"Lucía Paredes: {lucia}")
print(f"Votos nulos: {nulos}")
print(f"Total de votantes: {total}")

if ana > carlos and ana > lucia:
    print("Ganadora: Ana Torres")

elif carlos > ana and carlos > lucia:
    print("Ganador: Carlos Mendoza")

elif lucia > ana and lucia > carlos:
    print("Ganadora: Lucía Paredes")

else:
    print("Resultado: EMPATE")