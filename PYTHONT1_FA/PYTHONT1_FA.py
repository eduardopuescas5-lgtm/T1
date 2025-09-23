#Declaramos Variables
riesgo = ""
edad = 0
tiempo = 0
sueldo = 0.0
valor_propiedad = 0.0
tiene_propiedad = "" 

#Entrada de Datos
edad = int(input("Ingrese su edad: "))

#Clasificamos riesgo segun  la edad
if 18 <= edad <= 25:
    riesgo = "Alto"
elif 26 <= edad <= 35:
    riesgo = "Moderado alto"
elif 36 <= edad <= 50:
    riesgo = "Moderado Medio"
elif 51 <= edad <= 65:
    riesgo = "Bajo"
elif edad >= 66:
    riesgo = "Precaución"
else:
    riesgo = "Fuera de rango"

print(f"Su riesgo es {riesgo}")

#Evaluación segun riesgo
if riesgo == "Alto":
    tiempo = int(input("Ingrese tiempo laborando: "))
    sueldo = float(input("Ingrese sueldo: "))
    if tiempo > 5 and sueldo > 1500:
        credito = suedlo * 0.75
        print("Se le otorga una tarjeta de crédito con crédito de s/ {credito:.2f}")
    else:
        print("No cumple con los requisitos para crédito")

elif riesgo == "Moderado alto":
    tiempo = int(input("Ingrese tiempo laborando: "))
    sueldo = float(input("Ingrese sueldo: "))
    if tiempo >= 4 and sueldo > 4500:
        credito = sueldo * 1.20
        print(f"Se le otorga una tarjeta de credito con credito de s/ {credito:.2f} y un prestamo de s/10,000,00")
    else:
        print("No califica para credito ni prestamo")

elif riesgo == "Moderado Medio":
    tiempo = int(input("Ingrese tiempo laborando: "))
    sueldo = float(input("Ingrese sueldo: "))
    if sueldo > 8500:
        credito = sueldo * 1.50
        print(f"Se le otorga una tarjeta de credito con credito de s/ {credito:.2f} y un prestamo de s/20,000,00")
    elif 6000 <= sueldo <= 8499:
        credito = sueldo * 1.30
        print(f"Se le otorga una tarjeta de credito con credito de s/ {credito:.2f}")
    elif sueldo < 6000:
        print("Se le otorga un prestamo de s/15,000.00")
elif riesgo == "Bajo":
    tiempo = int(input("Ingrese tiempo laborando: "))
    if tiempo >= 10:
        print("Se le otorga una tarjeta de credito con credito de s/25,000.00 y un prestamo de s/50,000.00")
    elif 5 <= tiempo >=10:
        print("Se le otorga una tarjeta de credito con credito de s/25,000.00 y un prestamo de 50,000,00")

        