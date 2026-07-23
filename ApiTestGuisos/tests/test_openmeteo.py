import requests

from data.comidas import CITY

BASE_URL = "https://api.open-meteo.com/v1/forecast"


def test_clima_actual():

    response = requests.get(
        BASE_URL,
        params={
            "latitude": CITY["latitude"],
            "longitude": CITY["longitude"],
            "current": "temperature_2m"
        }
    )

    assert response.status_code == 200

    data = response.json()

    assert "current" in data
    assert "temperature_2m" in data["current"]


def test_temperatura_es_numero():

    response = requests.get(
        BASE_URL,
        params={
            "latitude": CITY["latitude"],
            "longitude": CITY["longitude"],
            "current": "temperature_2m"
        }
    )

    temperatura = response.json()["current"]["temperature_2m"]

    assert isinstance(temperatura, (int, float))


def test_coordenadas_invalidas():

    response = requests.get(
        BASE_URL,
        params={
            "latitude": 999,
            "longitude": 999,
            "current": "temperature_2m"
        }
    )

    assert response.status_code in [200, 400]