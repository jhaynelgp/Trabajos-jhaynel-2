# calculadora de jhaynel:Uso de funciones, bucles y condiciones en mi calculadora

def sumar(a, b):
    return a + b

def restar(a, b):
    return a - b

def multiplicar(a, b):
    return a * b

def dividir(a, b):
    return a / b   # quito la validacion del 0, porque no se puede dividir


# Aqui elegimos que operacion matematica uno quiere
def calculadora():
    while True:
        print("\n=== CALCULADORA ===")
        print("1. Sumar")
        print("2. Restar")
        print("3. Multiplicar")
        print("4. Dividir")
        print("5. Salir")

        opcion = input("Elige una operacion (1-5): ")

        if opcion in ["1", "2", "3", "4"]:
            try:
                num1 = float(input("Elige el primer número: "))
                num2 = float(input("Elige el segundo número: "))
            except ValueError:
                print("Debes elegir solo números.")
                continue

            if opcion == "1":
                print("Resultado:", sumar(num1, num2))
            elif opcion == "2":
                print("Resultado:", restar(num1, num2))
            elif opcion == "3":
                print("Resultado:", multiplicar(num1, num2))
            elif opcion == "4":
                print("Resultado:", dividir(num1, num2))

        elif opcion == "5":
            print("Saliendo de la calculadora...")
            break
        else:
            print("Opción no correcta, intentar de nuevo.")

# arrancar la calculadora
calculadora()
