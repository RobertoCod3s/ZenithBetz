function initAccountCategoryDropdown(container, categories) {
    //console.log("INIT called");
    //console.log("Categories:", categories);

    const accountTypeSelect = container.querySelector(".account-type");
    const categorySelect = container.querySelector(".category-select");
    const warning = container.querySelector(".category-warning");

    // console.log("accountTypeSelect:", accountTypeSelect);
    // console.log("categorySelect:", categorySelect);

    if (!accountTypeSelect || !categorySelect) {
        //console.log("Missing dropdowns — exiting init");
        return;
    }

    accountTypeSelect.addEventListener("change", () => {

        // console.log("Account type changed");

        categorySelect.innerHTML = '<option value="">-- Select Category --</option>';

        const selectedType = accountTypeSelect.value;
        //console.log("Selected type:", selectedType);

        if (!selectedType) {
            //console.log("No account type selected");
            categorySelect.disabled = true;

            if (warning) {
                warning.textContent = "Please select an Account Type first";
            }

            return;
        }

        if (warning) warning.textContent = "";
        categorySelect.disabled = false;
        //console.log("Available category keys:", Object.keys(categories));
        const items = categories[selectedType] || [];

       // console.log("Matched categories:", items);

        if (items.length === 0) {
            //console.log("No categories found for type:", selectedType);
        }

        items.forEach(item => {
            //console.log("Adding category:", item);

            const option = document.createElement("option");
            option.value = item.Name;
            option.text = item.Name;
            option.title = item.Description;

            categorySelect.appendChild(option);
        });

       // console.log("Dropdown updated");
    });
}