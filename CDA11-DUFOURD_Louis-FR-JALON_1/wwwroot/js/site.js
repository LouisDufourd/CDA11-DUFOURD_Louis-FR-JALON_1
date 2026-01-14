var array = document.querySelector('.text-danger ul li');

if (array.style.display === 'none') {
    array.parentElement.style.display = 'none';
}

document.querySelector('.validation').addEventListener('click', () => {
    if (array.style.display === 'none') {
        array.parentElement.style.display = 'none';
        array.parentElement.style.display = 'block';
    }
})