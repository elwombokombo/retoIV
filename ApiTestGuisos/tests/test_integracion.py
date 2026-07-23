import requests

from data.comidas import MEALS
from data.comidas import CITY

MEAL_URL = "https://www.themealdb.com/api/json/v1/1"
WEATHER_URL = "https://api.open-meteo.com/v1/forecast"


def test_veredicto_gastronomico():

    for meal in MEALS:

        comida = requests.get(
            f"{MEAL_URL}/search.php",
            params={"s": meal}
        )

        assert comida.status_code == 200

        assert comida.json()["meals"] is not None

        clima = requests.get(
            WEATHER_URL,
            params={
                "latitude": CITY["latitude"],
                "longitude": CITY["longitude"],
                "current": "temperature_2m"
            }
        )

        assert clima.status_code == 200

        temperatura = clima.json()["current"]["temperature_2m"]

        print()

        print(f"{meal}")

        print(f"Temperatura: {temperatura}°C")

        if temperatura < 15:
            print("VEREDICTO: Guiso oficialmente justificado.")
        else:
            print("VEREDICTO: Hace demasiado calor para un guiso.")