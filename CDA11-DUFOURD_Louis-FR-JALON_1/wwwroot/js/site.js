var array = document.querySelectorAll('.text-danger ul li')
const validator = document.querySelector('.validation-message')

if (array != null) {
    for (let i = 0; i < array.Count; i++) {
        const element = [i]

        if (element.style.display === 'none') {
            element.parentElement.style.display = 'none'
        }
    }
}

if (validator != null) {
    if (array[0].style.display === 'none') {
        validator.style.display = 'none'
    }

    validator.addEventListener('click', () => {
        validator.style.display = 'none'
    })
}

function quantityUpdate(productId) {
    const newQuantity = document.getElementById(`product_${productId}`).value;

    const currentUrl = new URL(document.URL)
    const url = `https://${currentUrl.hostname}:${currentUrl.port}/Panier/Definir/${productId}?quantity=${newQuantity}&returnUrl=/Panier#26`;

    fetch(url, { method: "GET" })
        .then((response) => console.log(response.status))
}