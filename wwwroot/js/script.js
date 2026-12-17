const slides = document.querySelectorAll('.slide');
let currentSlide = 0;

function nextSlide() {
    // Убираем класс active у текущей картинки
    slides[currentSlide].classList.remove('active');
    
    // Переходим к следующей (если была последняя, возвращаемся к 0)
    currentSlide = (currentSlide + 1) % slides.length;
    
    // Добавляем класс active новой картинке
    slides[currentSlide].classList.add('active');
}

// Запускаем таймер на 5000 мс (5 секунд)
setInterval(nextSlide, 3000);