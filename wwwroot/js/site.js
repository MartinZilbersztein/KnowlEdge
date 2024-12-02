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

/*POPUP INDEX*/
if (document.querySelector('.question-icon'))
{
  document.addEventListener("DOMContentLoaded", () => {
    const popupOverlay = document.getElementById("popupOverlay");
    const closePopup = document.getElementById("closePopup");
    const questionIcon = document.querySelector(".question-icon");

    if (!questionIcon) {
      console.error("El botón 'question-icon' no se encontró.");
    }

    
    questionIcon.addEventListener("click", () => {
      console.log("¡Clic en el icono de pregunta!");
      popupOverlay.classList.add("show"); 
    });

  
    closePopup.addEventListener("click", () => {
      console.log("Cerrando el popup...");
      popupOverlay.classList.remove("show"); 
    });

    
    popupOverlay.addEventListener("click", (e) => {
      if (e.target === popupOverlay) {
        console.log("Clic fuera del popup, cerrando...");
        popupOverlay.classList.remove("show");
      }
    });

    
    
      document.addEventListener("keydown", (e) => {
      if (e.key === "Escape") { 
        console.log("Tecla ESC presionada, cerrando popup...");
        popupOverlay.classList.remove("show"); 
      }
    });
  
  });
}

/*POPUP ELIMINAR CUENTA*/

{
    document.addEventListener("DOMContentLoaded", () => {
    const deleteAccountOverlay = document.getElementById("deleteAccountOverlay");
    const closeDeleteAccountPopup = document.getElementById("closePopup");
    const deleteAccountBtn = document.getElementById("deleteAccountBtn");
    const confirmDeleteBtn = document.getElementById("confirmDeleteBtn");
    const cancelDeleteBtn = document.getElementById("cancelDeleteBtn");

    deleteAccountBtn.addEventListener("click", () => {
      deleteAccountOverlay.classList.add("show");
    });

    
    closeDeleteAccountPopup.addEventListener("click", () => {
      deleteAccountOverlay.classList.remove("show"); 
    });

    // Cancelar la acción de eliminación
    cancelDeleteBtn.addEventListener("click", () => {
      deleteAccountOverlay.classList.remove("show"); 
    });

    // Confirmar la eliminación
    confirmDeleteBtn.addEventListener("click", () => {
      deleteAccountOverlay.classList.remove("show"); 
      
      document.addEventListener("DOMContentLoaded", () => {
        const deleteAccountForm = document.getElementById("deleteAccountForm");
    
        // Enviar el formulario con AJAX
        deleteAccountForm.addEventListener("submit", (e) => {
          e.preventDefault(); 
      
          // Obtener el valor de confirmación
          const confirmacion = document.querySelector('input[name="confirmacion"]').value.trim();
      
          if (confirmacion === "delete") {
              
              fetch('/Usuario/EliminarCuenta', {
                  method: 'POST', 
                  body: new FormData(deleteAccountForm), 
                  headers: {
                      
                  }
              })
              .then(response => response.json()) 
              .then(data => {
                  if (data.success) {
                      
                      const deletedAccountOverlay = document.getElementById("deleteAccountOverlay");
                      deletedAccountOverlay.classList.add("show"); 
                  } else {
                      
                      alert("Error: " + data.message);
                  }
              })
              .catch(error => {
                  console.error('Error al eliminar la cuenta:', error);
                  alert('Hubo un problema al procesar tu solicitud.');
              });
          } else {
              alert("Por favor, escribe 'delete' para confirmar.");
          }
      });
    });
    
      
    });

    
    deleteAccountOverlay.addEventListener("click", (e) => {
      if (e.target === deleteAccountOverlay) {
        deleteAccountOverlay.classList.remove("show");
      }
    });

    
    document.addEventListener("keydown", (e) => {
      if (e.key === "Escape") {
        deleteAccountOverlay.classList.remove("show"); 
      }
    });
  });
}


/*POPUP CERRAR SESIÓN*/
if (document.querySelector('.log-out-overlay'))
  {
    document.addEventListener("DOMContentLoaded", () => {
      const popupOverlay = document.getElementById("logOutOverlay");
      const closePopup = document.getElementById("cerrarPopup");
      const questionIcon = document.getElementById("logOutBtn");
      const botonCancelar = document.getElementById("cancelLogOutBtn");
      if (!questionIcon) {
        console.error("El botón 'question-icon' no se encontró.");
      }
  
      
      questionIcon.addEventListener("click", () => {
        popupOverlay.classList.add("show"); 
      });
  
      
      closePopup.addEventListener("click", () => {
        console.log("Cerrando el popup...");
        popupOverlay.classList.remove("show");
      });
  
      
      popupOverlay.addEventListener("click", (e) => {
        if (e.target === popupOverlay) {
          console.log("Clic fuera del popup, cerrando...");
          popupOverlay.classList.remove("show");
        }
      });
  
      
      document.addEventListener("keydown", (e) => {
        if (e.key === "Escape") {
          console.log("Tecla ESC presionada, cerrando popup...");
          popupOverlay.classList.remove("show");
        }
      });
      
      botonCancelar.addEventListener("click", () => {
        console.log("Cerrando el popup...");
        popupOverlay.classList.remove("show");
      });
      
    });
  }

  /*POPUP CAMBIAR CONTRASEÑA*/
  if (document.querySelector('.change-password-overlay'))
    {
      document.addEventListener("DOMContentLoaded", () => {
        const popupOverlay = document.getElementById("changePasswordOverlay");
        const closePopup = document.getElementById("cerrarPopupPassword");
        const questionIcon = document.getElementById("changePasswordBtn");
        const botonCancelar = document.getElementById("cancelChangePasswordBtn");
        if (!questionIcon) {
          console.error("El botón 'question-icon' no se encontró.");
        }
    
        
        questionIcon.addEventListener("click", () => {
          popupOverlay.classList.add("show"); 
        });
    
        
        closePopup.addEventListener("click", () => {
          console.log("Cerrando el popup...");
          popupOverlay.classList.remove("show");
        });
    
        
        popupOverlay.addEventListener("click", (e) => {
          if (e.target === popupOverlay) {
            console.log("Clic fuera del popup, cerrando...");
            popupOverlay.classList.remove("show");
          }
        });
    
        
        document.addEventListener("keydown", (e) => {
          if (e.key === "Escape") { 
            console.log("Tecla ESC presionada, cerrando popup...");
            popupOverlay.classList.remove("show");
          }
        });
        
        botonCancelar.addEventListener("click", () => {
          console.log("Cerrando el popup...");
          popupOverlay.classList.remove("show"); // Eliminar la clase para ocultar
        });
        
      });
    }




    /*PREVENIR EL ENVÍO DEL FORMULARIO SIN DATOS*/
    document.addEventListener("DOMContentLoaded", function () {
      document.getElementById('form-perfil').addEventListener('submit', function (event) {
          const inputs = document.querySelectorAll('#form-perfil input[type="text"], #form-perfil input[type="email"]');
          let algunoConDatos = false;
  
          
          inputs.forEach(input => {
              if (input.value.trim() !== '') {
                  algunoConDatos = true;
              }
          });
  
          
          if (!algunoConDatos) {
              event.preventDefault();
              let alerta = document.getElementById("alerta");
              alerta.classList.add("alert-warning");
              alerta.classList.remove("alert-danger");
              alerta.classList.remove("alert-success");
              alerta.classList.add("show");
              alerta.innerHTML = "Por favor, ingresá algún dato";
          }
      });
  });


  /*CAMBIAR CONTRASEÑA*/
  document.getElementById('cambiarContraseña').addEventListener('submit', async function (event) {
    event.preventDefault();

    const formData = new FormData(event.target);
    const contraseña = formData.get('contraseña');
    const confirmacionContraseña = formData.get('confirmacionContraseña');
    const alerta = document.getElementById("alertacontraseña");
    const popupExito = document.getElementById("popupExito");

   
    if (contraseña !== confirmacionContraseña) {
        alerta.classList.add("show");
        return;
    } else {
        alerta.classList.remove("show");
    }

    try {
        const response = await fetch('/Usuario/CambiarContraseña', {
            method: 'POST',
            body: formData
        });

        
        if (!response.ok) {
            throw new Error('La solicitud no fue exitosa');
        }

        
        const text = await response.text();
        console.log('Respuesta del servidor (texto):', text);

        
        let data;
        try {
            data = text ? JSON.parse(text) : null;
        } catch (error) {
            console.error("Error al parsear JSON:", error);
            data = { sePudoCambiar: false, message: 'Error al procesar la respuesta del servidor' };
        }

        
        if (data && data.sePudoCambiar) {
            
            document.getElementById("changePasswordOverlay").classList.remove('show');
            popupExito.classList.add('show'); 
        } else {
            alert("Error: " + (data ? data.message : "Respuesta vacía o inválida"));
        }
    } catch (error) {
        console.error('Error al cambiar la contraseña:', error);
        alert('Hubo un problema al procesar tu solicitud.');
    }
});


document.getElementById("cerrarPopupExitoPassword").addEventListener('click', () => {
  document.getElementById("popupExito").classList.remove('show');
});

document.getElementById("volver").addEventListener('click', () => {
  document.getElementById("popupExito").classList.remove('show');
});



popupExito.addEventListener("click", (e) => {
  if (e.target === popupExito) {
    console.log("Clic fuera del popup, cerrando...");
    popupExito.classList.remove("show");
  }
});



document.addEventListener("keydown", (e) => {
  if (e.key === "Escape") { 
    console.log("Tecla ESC presionada, cerrando popup...");
    popupExito.classList.remove("show"); 
  }
});



/*ELIMINAR CUENTA*/
document.getElementById('deleteAccountForm').addEventListener('submit', async function (event) {
  event.preventDefault();

  const formData = new FormData(event.target);
  const contraseña = formData.get('confirmacion');
  const alerta = document.getElementById("alertaborrarcuenta");
  const popupExito = document.getElementById("deletedAccountOverlay");

  
  if (contraseña !== "delete") {
      alerta.classList.add("show");
      return;
  } else {
      alerta.classList.remove("show");
  }

  try {
      const response = await fetch('/Usuario/EliminarCuenta', {
          method: 'POST',
          body: formData
      });

      
      if (!response.ok) {
          throw new Error('La solicitud no fue exitosa');
      }

      
      const text = await response.text();
      console.log('Respuesta del servidor (texto):', text);

      
      let data;
      try {
          data = text ? JSON.parse(text) : null;
      } catch (error) {
          console.error("Error al parsear JSON:", error);
          data = { sePudoCambiar: false, message: 'Error al procesar la respuesta del servidor' };
      }

      
      if (data && data.sePudoCambiar) {
          
          document.getElementById("deleteAccountOverlay").classList.remove('show');
          popupExito.classList.add('show'); 
      } else {
          alert("Error: " + (data ? data.message : "Respuesta vacía o inválida"));
      }
  } catch (error) {
      console.error('Error al cambiar la contraseña:', error);
      alert('Hubo un problema al procesar tu solicitud.');
  }
});


document.getElementById("cerrarPopUpEliminada").addEventListener('click', () => {
document.getElementById("deletedAccountOverlay").classList.remove('show');
});

document.getElementById("botonSalir").addEventListener('click', () => {
document.getElementById("deletedAccountOverlay").classList.remove('show');
});
document.getElementById("botonSalir2").addEventListener('click', () => {
  document.getElementById("deletedAccountOverlay").classList.remove('show');
});
  



popupExito.addEventListener("click", (e) => {
if (e.target === popupExito) {
  console.log("Clic fuera del popup, cerrando...");
  popupExito.classList.remove("show");
}
});



document.addEventListener("keydown", (e) => {
if (e.key === "Escape") { 
  console.log("Tecla ESC presionada, cerrando popup...");
  popupExito.classList.remove("show"); 
}
});

  

