//// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
//// for details on configuring this project to bundle and minify static web assets.

//// Write your JavaScript code.

$(document).ready(function () {

    var successMsg = $("#tempSuccessData").val();
    if (successMsg && successMsg.trim() !== "") {
        $("#successModalMessage").text(successMsg);
        var sModalElement = document.getElementById('successModal');
        if (sModalElement) {
            var sModal = new bootstrap.Modal(sModalElement);
            sModal.show();
        }
    }
   
        showValidationPopup();
    

    $(document).on("click", "button[type='submit'], input[type='submit']", function () {
        setTimeout(function () {
            showValidationPopup();
        }, 200); 
    });
});

function showValidationPopup() {
    var errorMessages = [];

    $(".field-validation-error, .validation-summary-errors ul li").each(function () {
        var text = $(this).text().trim();
        if (text && text !== "" && text !== "true") {
            errorMessages.push(text);
        }
    });

    if (errorMessages.length > 0) {
        var uniqueErrors = [...new Set(errorMessages)];
        var listHtml = "<ul class='text-danger mb-0'>";
        uniqueErrors.forEach(function (msg) {
            listHtml += "<li class=''>" + msg + "</li>";
        });
        listHtml += "</ul>";

        $("#globalErrorModalBody").html(listHtml);

        var modalElement = document.getElementById('globalErrorModal');
        if (modalElement) {
            var errorModal = new bootstrap.Modal(modalElement);
            errorModal.show();
        }
    }
}

