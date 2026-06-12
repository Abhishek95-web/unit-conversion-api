async function convertUnits() {

    const value =
        parseFloat(document.getElementById("value").value);

    const fromUnit =
        document.getElementById("fromUnit").value;

    const toUnit =
        document.getElementById("toUnit").value;

    const response = await fetch(
        "/api/conversion/convert",
        {
            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify({
                value: value,
                fromUnit: fromUnit,
                toUnit: toUnit
            })
        }
    );

    const data = await response.json();

    const resultDiv =
        document.getElementById("result");

    if (response.ok) {

        resultDiv.innerHTML =
            `${value} ${fromUnit} = 
             ${data.convertedValue} ${toUnit}`;

    } else {

        resultDiv.innerHTML =
            data.message || "Conversion failed.";
    }
}