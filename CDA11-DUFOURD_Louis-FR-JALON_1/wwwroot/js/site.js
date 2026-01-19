var array = document.querySelectorAll('.text-danger ul li')

if (array != null) {
    for (let i = 0; i < array.Count; i++) {
        const element = [i]

        if (element.style.display === 'none') {
            element.parentElement.style.display = 'none'
        }
    }
}

const validator = document.querySelector('.validation-message')

if (validator != null) {
    if (array[0].style.display === 'none') {
        validator.style.display = 'none'
    }

    validator.addEventListener('click', () => {
        validator.style.display = 'none'
    })
}