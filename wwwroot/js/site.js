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
// document.querySelectorAll('.busquedas-contenedor').forEach(carouselContainer => {
//   const prevButton = carouselContainer.querySelector('.arrow-left');
//   const nextButton = carouselContainer.querySelector('.arrow-right');
//   const carousel = carouselContainer.querySelector('.busquedas');
//   const cards = carousel.querySelectorAll('.card');
  
//   // Ajustamos el cálculo de cardWidth para que se alinee correctamente con el diseño
//   const cardWidth = cards[0].offsetWidth + parseInt(getComputedStyle(cards[0]).marginRight) * 2; // El doble de margen, ya que hay un margen a ambos lados
  
//   const visibleCards = 4;  // Número de cards visibles
//   const totalCards = cards.length;

//   let currentTransform = 0;

//   // Función para mover el carrusel a la derecha
//   function moveRight() {
//     // Evitar que se desplace más allá del final
//     if (Math.abs(currentTransform) >= (totalCards - visibleCards) * cardWidth) return; 
//     currentTransform -= cardWidth;
//     carousel.style.transform = `translateX(${currentTransform}px)`;

//     // Desactivar el botón de "next" si llegamos al final
//     if (Math.abs(currentTransform) >= (totalCards - visibleCards) * cardWidth) {
//       nextButton.disabled = true;
//     }
//     prevButton.disabled = false;
//   }

//   // Función para mover el carrusel a la izquierda
//   function moveLeft() {
//     // Evitar que se desplace más allá del inicio
//     if (currentTransform >= 0) return; 
//     currentTransform += cardWidth;
//     carousel.style.transform = `translateX(${currentTransform}px)`;

//     // Desactivar el botón de "prev" si estamos en el inicio
//     if (currentTransform >= 0) {
//       prevButton.disabled = true;
//     }
//     nextButton.disabled = false;
//   }

//   // Añadir eventos de clic a los botones de navegación
//   prevButton.addEventListener('click', moveLeft);
//   nextButton.addEventListener('click', moveRight);

//   // Desactivar el botón de "prev" al principio
//   if (currentTransform >= 0) {
//     prevButton.disabled = true;
//   }
// });


document.addEventListener("DOMContentLoaded", () => {
  const popupOverlay = document.getElementById("popupOverlay");
  const closePopup = document.getElementById("closePopup");
  const questionIcon = document.querySelector(".question-icon");

  // Mostrar el popup
  questionIcon.addEventListener("click", () => {
    popupOverlay.classList.add("show"); // Agregar la clase para mostrar
  });

  // Cerrar el popup
  closePopup.addEventListener("click", () => {
    popupOverlay.classList.remove("show"); // Eliminar la clase para ocultar
  });

  // Cerrar al hacer clic fuera del popup
  popupOverlay.addEventListener("click", (e) => {
    if (e.target === popupOverlay) {
      popupOverlay.classList.remove("show");
    }
  });
  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape") { // Si la tecla presionada es "Esc"
      popupOverlay.classList.remove("show"); // Cierra el popup
    }
  });
});


/*CARRUSEL*/
let indiceActual = 0;
const cards = document.querySelectorAll('.card'); // Seleccionamos todas las cards
const totalCards = cards.length; // Total de cards
const flechaIzquierda = document.querySelector('.arrow-left'); // Flecha izquierda
const flechaDerecha = document.querySelector('.arrow-right'); // Flecha derecha
const carrusel = document.querySelector('.busquedas'); // Contenedor del carrusel

const cardsPorPagina = 4; // Número de cards visibles al mismo tiempo

// Función para mover el carrusel
function moverCarrusel(direccion) {
  indiceActual += direccion; // Cambiar el índice

  // Limitar el índice dentro del rango válido
  if (indiceActual < 0) {
    indiceActual = 0; // No permitir desplazarse más allá del inicio
  }
  if (indiceActual > totalCards - cardsPorPagina) {
    indiceActual = totalCards - cardsPorPagina; // No permitir desplazarse más allá del final
  }

  // Desplazar el carrusel
  carrusel.style.transform = `translateX(-${indiceActual * (100 / cardsPorPagina)}%)`;

  // Actualizar visibilidad de las flechas
  actualizarFlechas();
}

// Función para actualizar la visibilidad de las flechas
function actualizarFlechas() {
  // Flecha izquierda: ocultar si estamos en el inicio
  if (indiceActual === 0) {
    flechaIzquierda.classList.add('disabled');
  } else {
    flechaIzquierda.classList.remove('disabled');
  }

  // Flecha derecha: ocultar si estamos en el final
  if (indiceActual === totalCards - cardsPorPagina) {
    flechaDerecha.classList.add('disabled');
  } else {
    flechaDerecha.classList.remove('disabled');
  }
}

// Inicializamos las flechas en el estado correcto
actualizarFlechas();

// Agregar evento a las flechas
flechaIzquierda.addEventListener('click', () => moverCarrusel(-1)); // Flecha izquierda
flechaDerecha.addEventListener('click', () => moverCarrusel(1)); // Flecha derecha
