// Approximate bounding boxes for each SA province (SW corner, NE corner)
const provinceBounds = {
    "Eastern Cape": { sw: [-34.30, 22.50], ne: [-30.20, 30.50] },
    "Free State": { sw: [-30.70, 24.30], ne: [-26.80, 29.90] },
    "Gauteng": { sw: [-26.60, 27.50], ne: [-25.40, 28.80] },
    "KwaZulu-Natal": { sw: [-31.10, 28.80], ne: [-26.80, 32.90] },
    "Limpopo": { sw: [-25.50, 26.30], ne: [-22.10, 31.90] },
    "Mpumalanga": { sw: [-27.30, 28.90], ne: [-24.10, 32.10] },
    "North West": { sw: [-27.90, 22.50], ne: [-24.60, 27.90] },
    "Northern Cape": { sw: [-34.90, 16.40], ne: [-26.90, 25.70] },
    "Western Cape": { sw: [-34.90, 17.80], ne: [-30.40, 24.90] }
};

let autocompleteService;
let placesService;
let selectedCityBounds = null;

window.addEventListener("load", function () {
    autocompleteService = new google.maps.places.AutocompleteService();
    // PlacesService needs a map or a dummy div — it's never rendered
    placesService = new google.maps.places.PlacesService(document.createElement("div"));

    document.getElementById("<%= ProvinceDropDown.ClientID %>")
        .addEventListener("change", onProvinceChanged);

    setupAutocomplete("CityInput", "CitySuggestions", "CityHidden", getCityBounds, onCitySelected);
    setupAutocomplete("SuburbInput", "SuburbSuggestions", "SuburbHidden", getSuburbBounds, null);
});

function onProvinceChanged() {
    const cityInput = document.getElementById("CityInput");
    const suburbInput = document.getElementById("SuburbInput");

    cityInput.value = "";
    suburbInput.value = "";
    selectedCityBounds = null;
    suburbInput.disabled = true;
    suburbInput.placeholder = "Select a city first";

    const province = document.getElementById("<%= ProvinceDropDown.ClientID %>").value;
    if (province) {
        cityInput.disabled = false;
        cityInput.placeholder = "Type a city";
    } else {
        cityInput.disabled = true;
        cityInput.placeholder = "Select a province first";
    }
}

function getCityBounds() {
    const province = document.getElementById("<%= ProvinceDropDown.ClientID %>").value;
    const b = provinceBounds[province];
    if (!b) return null;
    return new google.maps.LatLngBounds(
        new google.maps.LatLng(b.sw[0], b.sw[1]),
        new google.maps.LatLng(b.ne[0], b.ne[1])
    );
}

function getSuburbBounds() {
    return selectedCityBounds; // set once a city is picked
}

function onCitySelected(place) {
    document.getElementById("SuburbInput").disabled = false;
    document.getElementById("SuburbInput").placeholder = "Type a suburb";
    document.getElementById("SuburbInput").value = "";

    if (place.geometry && place.geometry.viewport) {
        selectedCityBounds = place.geometry.viewport;
    } else if (place.geometry && place.geometry.location) {
        // Fallback: small manual box around the point (~15km)
        const lat = place.geometry.location.lat();
        const lng = place.geometry.location.lng();
        selectedCityBounds = new google.maps.LatLngBounds(
            new google.maps.LatLng(lat - 0.15, lng - 0.15),
            new google.maps.LatLng(lat + 0.15, lng + 0.15)
        );
    }
}

function setupAutocomplete(inputId, listId, hiddenId, getBounds, onSelect) {
    const input = document.getElementById(inputId);
    const list = document.getElementById(listId);
    const hidden = document.getElementById(hiddenId);

    input.addEventListener("input", function () {
        const query = input.value.trim();
        hidden.value = ""; // typed manually — clear any previously selected place id
        list.innerHTML = "";

        if (!query) return;

        const bounds = getBounds();
        if (!bounds) return; // no parent selected yet — show nothing

        autocompleteService.getPlacePredictions(
            {
                input: query,
                componentRestrictions: { country: "za" },
                bounds: bounds,
                strictBounds: true // hard restriction — results outside bounds are excluded entirely
            },
            function (predictions, status) {
                list.innerHTML = "";
                if (status !== google.maps.places.PlacesServiceStatus.OK || !predictions) {
                    return; // nothing associated — list stays empty, exactly as required
                }
                predictions.forEach(function (p) {
                    const li = document.createElement("li");
                    li.textContent = p.description;
                    li.addEventListener("click", function () {
                        input.value = p.description;
                        hidden.value = p.place_id;
                        list.innerHTML = "";

                        if (onSelect) {
                            placesService.getDetails({ placeId: p.place_id }, function (place, detailStatus) {
                                if (detailStatus === google.maps.places.PlacesServiceStatus.OK) {
                                    onSelect(place);
                                }
                            });
                        }
                    });
                    list.appendChild(li);
                });
            }
        );
    });

    // Close suggestions when clicking elsewhere
    document.addEventListener("click", function (e) {
        if (e.target !== input) list.innerHTML = "";
    });
}