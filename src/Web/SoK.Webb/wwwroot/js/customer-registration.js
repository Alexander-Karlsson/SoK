function updateCustomerFields() {
    const customerType = document.getElementById("Input.CustomerType");
    const privateFields = document.getElementById("privatePersonFields");
    const companyFields = document.getElementById("companyFields");

    if (!customerType || !privateFields || !companyFields) {
        return;
    }

    const isCompany = customerType.value === "Company";

    privateFields.hidden = isCompany;
    companyFields.hidden = !isCompany;
}

document.addEventListener("change", function (event) {
    if (event.target.id === "Input.CustomerType") {
        updateCustomerFields();
    }
});

document.addEventListener("DOMContentLoaded", updateCustomerFields);

Blazor.addEventListener("enhancedload", updateCustomerFields);