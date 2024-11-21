// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// const html = document.querySelector("#tema");
// const htmlColorMode = document.querySelector(".site-theme");
// html.setAttribute("data-bs-theme",localStorage.getItem("tema"));
// document.getElementById("themeSelector").src= localStorage.getItem("img");

// htmlColorMode.addEventListener("click", () => {
//     if(html.getAttribute("data-bs-theme") === "dark"){
//         localStorage.setItem("tema","light");
//         localStorage.setItem("img","/images/luna.png");
//     }
//     else{
//         localStorage.setItem("tema","dark");
//         localStorage.setItem("img","/images/sol.png");
//     }
//     html.setAttribute("data-bs-theme",localStorage.getItem("tema"));
//     document.getElementById("themeSelector").src= localStorage.getItem("img");
// })

/*VISTA DE PRUEBA*/
// const carousel = document.querySelector('.busquedas');
// const cards = document.querySelectorAll('.card');
// const leftArrow = document.querySelector('.arrow-left');
// const rightArrow = document.querySelector('.arrow-right');
// let currentIndex = 0;
// const cardsVisible = 4; // Número de cards visibles
// const cardWidth = cards[0].offsetWidth + 10; // Incluye margen

// // Función para actualizar la posición del carrusel
// const updateCarousel = () => {
//   const offset = currentIndex * cardWidth;
//   carousel.style.transform = `translateX(-${offset}px)`;
// };

// // Función para actualizar el estado de las flechas
// const updateArrows = () => {
//   leftArrow.classList.toggle('disabled', currentIndex === 0);
//   rightArrow.classList.toggle('disabled', currentIndex >= cards.length - cardsVisible);
// };

// // Inicializa el carrusel
// updateCarousel();
// updateArrows();

// // Mueve el carrusel hacia la derecha
// rightArrow.addEventListener('click', () => {
//   // Solo se mueve si no hemos llegado al final
//   if (currentIndex < cards.length) {
//     currentIndex++;
//     updateCarousel();
//     updateArrows();
//   }
// });

// // Mueve el carrusel hacia la izquierda
// leftArrow.addEventListener('click', () => {
//   // Solo se mueve si no hemos llegado al principio
//   if (currentIndex > 0) {
//     currentIndex--;
//     updateCarousel();
//     updateArrows();
//   }
// });

// // Ajusta el carrusel cuando cambia el tamaño de la ventana
// window.addEventListener('resize', () => {
//   // Se vuelve a recalcular el desplazamiento
//   carousel.style.transition = 'none';
//   updateCarousel();
//   setTimeout(() => carousel.style.transition = 'transform 0.5s ease-in-out', 50); // Para restaurar la transición
// });
// Selecciona todos los contenedores de carruseles
// Selecciona todos los contenedores de carruseles
document.querySelectorAll('.busquedas-contenedor').forEach(carouselContainer => {
  const prevButton = carouselContainer.querySelector('.arrow-left');
  const nextButton = carouselContainer.querySelector('.arrow-right');
  const carousel = carouselContainer.querySelector('.busquedas');
  const cards = carousel.querySelectorAll('.card');
  
  // Ajustamos el cálculo de cardWidth para que se alinee correctamente con el diseño
  const cardWidth = cards[0].offsetWidth + parseInt(getComputedStyle(cards[0]).marginRight) * 2; // El doble de margen, ya que hay un margen a ambos lados
  
  const visibleCards = 4;  // Número de cards visibles
  const totalCards = cards.length;

  let currentTransform = 0;

  // Función para mover el carrusel a la derecha
  function moveRight() {
    // Evitar que se desplace más allá del final
    if (Math.abs(currentTransform) >= (totalCards - visibleCards) * cardWidth) return; 
    currentTransform -= cardWidth;
    carousel.style.transform = `translateX(${currentTransform}px)`;

    // Desactivar el botón de "next" si llegamos al final
    if (Math.abs(currentTransform) >= (totalCards - visibleCards) * cardWidth) {
      nextButton.disabled = true;
    }
    prevButton.disabled = false;
  }

  // Función para mover el carrusel a la izquierda
  function moveLeft() {
    // Evitar que se desplace más allá del inicio
    if (currentTransform >= 0) return; 
    currentTransform += cardWidth;
    carousel.style.transform = `translateX(${currentTransform}px)`;

    // Desactivar el botón de "prev" si estamos en el inicio
    if (currentTransform >= 0) {
      prevButton.disabled = true;
    }
    nextButton.disabled = false;
  }

  // Añadir eventos de clic a los botones de navegación
  prevButton.addEventListener('click', moveLeft);
  nextButton.addEventListener('click', moveRight);

  // Desactivar el botón de "prev" al principio
  if (currentTransform >= 0) {
    prevButton.disabled = true;
  }
});
;



