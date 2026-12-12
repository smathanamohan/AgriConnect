document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("globalSearch");
    const searchResults = document.getElementById("searchResults");

    if (!searchInput || !searchResults) {
        return;
    }

    let searchTimer;

    searchInput.addEventListener("input", function () {

        clearTimeout(searchTimer);

        const term = searchInput.value.trim();

        if (term.length < 2) {
            searchResults.innerHTML = "";
            searchResults.style.display = "none";
            return;
        }

        searchTimer = setTimeout(async function () {

            try {
                const response = await fetch(
                    "/Search/Search?term=" + encodeURIComponent(term)
                );

                if (!response.ok) {
                    searchResults.style.display = "none";
                    return;
                }

                const data = await response.json();

                searchResults.innerHTML = "";

                function addResults(title, items, nameProperty) {

                    if (!items || items.length === 0) {
                        return;
                    }

                    const group = document.createElement("div");
                    group.className = "search-group";

                    const heading = document.createElement("strong");
                    heading.textContent = title;
                    group.appendChild(heading);

                    items.forEach(function (item) {

                        const resultItem = document.createElement("div");
                        resultItem.className = "search-item";

                        resultItem.textContent =
                            item[nameProperty] || "View Details";

                        group.appendChild(resultItem);
                    });

                    searchResults.appendChild(group);
                }

                addResults("Products", data.Products, "ProductName");
                addResults("Farmer Requests", data.FarmerRequests, "ProductName");
                addResults("Quotations", data.Quotations, "ProductName");
                addResults("Deliveries", data.Deliveries, "DeliveryLocation");

                if (searchResults.innerHTML === "") {
                    const noResult = document.createElement("div");
                    noResult.className = "search-item";
                    noResult.textContent = "No results found";
                    searchResults.appendChild(noResult);
                }

                searchResults.style.display = "block";

            } catch (error) {
                console.error("Search error:", error);
                searchResults.style.display = "none";
            }

        }, 300);
    });

    document.addEventListener("click", function (event) {

        if (!searchInput.contains(event.target) &&
            !searchResults.contains(event.target)) {

            searchResults.style.display = "none";
        }
    });

});
