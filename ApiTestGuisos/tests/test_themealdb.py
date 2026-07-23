import requests
from jsonschema import validate

from data.comidas import MEALS

BASE_URL = "https://www.themealdb.com/api/json/v1/1"

meal_schema = {
    "type": "object",
    "properties": {
        "idMeal": {"type": "string"},
        "strMeal": {"type": "string"},
        "strCategory": {"type": "string"},
        "strArea": {"type": "string"}
    },
    "required": [
        "idMeal",
        "strMeal",
        "strCategory",
        "strArea"
    ]
}


def test_busqueda_guisos():

    for meal in MEALS:

        response = requests.get(
            f"{BASE_URL}/search.php",
            params={"s": meal}
        )

        assert response.status_code == 200

        data = response.json()

        assert data["meals"] is not None


def test_esquema():

    response = requests.get(
        f"{BASE_URL}/search.php",
        params={"s": "Beef Stew"}
    )

    comida = response.json()["meals"][0]

    validate(instance=comida, schema=meal_schema)


def test_busqueda_inexistente():

    response = requests.get(
        f"{BASE_URL}/search.php",
        params={"s": "xxxxxxxxxxxxxxxx"}
    )

    assert response.status_code == 200
    assert response.json()["meals"] is None


def test_id_inexistente():

    response = requests.get(
        f"{BASE_URL}/lookup.php",
        params={"i": "999999999"}
    )

    assert response.status_code == 200
    assert response.json()["meals"] is None