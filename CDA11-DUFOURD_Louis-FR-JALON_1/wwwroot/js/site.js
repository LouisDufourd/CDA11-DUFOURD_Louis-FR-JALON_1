var array = document.querySelectorAll('.text-danger ul li')

if (array != null) {
    for (let i = 0; i < array.Count; i++) {
        const element = [i]

        if (element.style.display === 'none') {
            element.parentElement.style.display = 'none'
        }
    }
}

const validator = document.querySelector('.validation')

if (validator != null) {
    validator.addEventListener('click', () => {
        if (array.style.display === 'none') {
            array.parentElement.style.display = 'none';
            array.parentElement.style.display = 'block';
        }
    })
}