function initAccountCategoryDropdown(container, categories) {
    const accountTypeSelect = container.querySelector(".account-type");
    const categorySelect = container.querySelector(".category-select");
    const warning = container.querySelector(".category-warning");
   

    if (!accountTypeSelect || !categorySelect)
    {

        return;
    }
   
    accountTypeSelect.addEventListener("change", () => {

        categorySelect.innerHTML = '<option value="">-- Select Category --</option>';

        const selectedType = accountTypeSelect.value;

        if (!selectedType) {
            categorySelect.disabled = true;
            warning.textContent = "Please select an Account Type first";
            return;
        }
        if (warning) warning.textContent = "";
        categorySelect.disabled = false;

        const items = categories[selectedType] || [];

        items.forEach(item => {
            const option = document.createElement("option");
            option.value = item.Name;
            option.text = item.Name;
            option.title = item.Description;


            categorySelect.appendChild(option);
        });
    });
}