/* Carrusel */
const Carrusel = document.querySelectorAll('.carousel');
if (window.matchMedia("(min-width:576px)").matches) {
  var carouselWidth = $('.carousel-inner')[0].scrollWidth;
  var cardWidth = $('.carousel-item').width();

  var scrollPositionPolitica = 0;
  var scrollPositionDeportes = 0;
  $('.carousel-control-next').on('click', function() {
      console.log('next');
      if($('#carouselPolitica')){
        scrollPositionPolitica = scrollPositionPolitica + cardWidth;
        $(Carrusel[0]).animate({scrollLeft: scrollPositionPolitica}, 600)
      }
      else if($('#carouselDeportes')){
        scrollPositionDeportes = scrollPositionDeportes + cardWidth;
        $(Carrusel[1]).animate({scrollLeft: scrollPositionDeportes}, 600)
      }
  });
  $('.carousel-control-prev').on('click', function() {
      console.log('next');
      if($('#carouselPolitica')){
        scrollPositionPolitica = scrollPositionPolitica - cardWidth;
        $('.carousel-inner').animate({scrollLeft: scrollPositionPolitica}, 600)
      }
      else if($('#carouselDeportes')){
        scrollPositionDeportes = scrollPositionDeportes - cardWidth;
        $('#carouselDeportes .carousel-inner').animate({scrollLeft: scrollPositionDeportes}, 600)
      }
  });
}
else{
  $(CarruselDeportes).addClass('slide');
}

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