function quantityUpdate(productId) {
    const newQuantity = document.getElementById(`product_${productId}`).value;

    const currentUrl = new URL(document.URL)
    const url = `https://${currentUrl.hostname}:${currentUrl.port}/Panier/Definir/${productId}?quantity=${newQuantity}&returnUrl=/Panier#26`;

    fetch(url, { method: "GET" })
        .then((response) => console.log(response.status))
}