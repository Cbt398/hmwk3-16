$(() => {
    $("input, select").on("input change", function () {
        ensureFormValidity();
    });

    $("#carTypeSelect").on('change', function () {
        const leather = $("#leatherSeatsCheck");
        if ($("#carTypeSelect").val() === "SportsCar") {
            leather.prop("checked", true);
            leather.prop("disabled", true);
            $("form").append("<input type='hidden' id='leather-hidden' name='LeatherSeats' value='true' />");
        } else {
            leather.prop("disabled", false);
            $("#leather-hidden").remove();
        }
    });

    function ensureFormValidity() {
        const make = $("#make").val().trim();
        const model = $("#model").val().trim();
        const year = $("#year").val().trim();
        const price = $("#price").val().trim();
        const carType = $("#carTypeSelect").val();
        const isFormValid =
            make.length > 0 &&
            model.length > 0 &&
            year.length > 0 &&
            price.length > 0 &&
            carType.length > 0;
        $(".btn-primary").prop("disabled", !isFormValid);
    }
});



