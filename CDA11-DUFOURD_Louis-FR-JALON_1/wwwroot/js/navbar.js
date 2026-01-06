const burgerButton = document.getElementById('burgerButton')
const filterButton = document.getElementById('filterButton')
const sensCheckbox = document.getElementById('sens')

let wasBigger = window.outerWidth > 769;
resize();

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
    const userInfo = document.getElementById('userInfo')
    const top = document.getElementById('top')
    if (window.outerWidth > 769) {
        menu.hidden = false;
        wasBigger = true;
        if(userInfo !== null) {
            top.appendChild(userInfo)
        }
    }
    else if (wasBigger && window.outerWidth <= 768) {
        menu.hidden = true;
        wasBigger = false;
        if(userInfo !== null) {
            menu.appendChild(userInfo)
        }
    }
}