const burgerButton = document.getElementById('burgerButton')
const filterButton = document.getElementById('filterButton')
const sensCheckbox = document.getElementById('sens')

let wasBigger = window.outerWidth > 769
resize()
getUserNames()

burgerButton.addEventListener('click', () => navbar())
filterButton.addEventListener('click', () => filter())
sensCheckbox.addEventListener('change', () => sens())
window.addEventListener('resize', () => resize())

function navbar() {
    const menu = document.getElementById('menu')
    menu.toggleAttribute('hidden')
    burgerButton.setAttribute('aria-expanded', !menu.hasAttribute('hidden'))
}

function filter() {
    const filter = document.getElementById('filters')
    filter.toggleAttribute('hidden')
    filterButton.setAttribute('aria-expanded', !filter.hasAttribute('hidden'))
}

function sens() {
    let labels = [...document.getElementsByTagName('label')]
    labels = labels.filter((label) => label.getAttribute('for') === 'sens')

    labels.forEach(label => {
        if(sensCheckbox.checked) {
            label.innerText = 'Ascendant'
        }
        else {
            label.innerText = 'Descendant'
        }
    })
}

function resize() {
    const menu = document.getElementById('menu')
    if (window.outerWidth > 769) {
        menu.hidden = false
        wasBigger = true
    }
    else if (wasBigger && window.outerWidth <= 768) {
        menu.hidden = true
        wasBigger = false
    }
}

async function getUserNames() {

    const firstname = document.getElementById('userFirstname')
    const lastname = document.getElementById('userLastname')
    const userId = document.getElementById('userId')
    const currentUrl = new URL(document.URL)

    if (userId === null) {
        return;
    }

    const url = 'https://' + currentUrl.hostname + ':' + currentUrl.port + '/Acces/GetUsernames/' + userId.value

    try {
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error(`Response status: ${response.status}`);
        }

        const result = await response.json();

        firstname.innerText = result.firstname
        lastname.innerText = result.lastname
    } catch (error) {
        console.error(error.message);
    }
}