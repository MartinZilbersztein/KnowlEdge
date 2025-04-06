/* Carrusel */
if(document.querySelector('.carousel')){
  if (window.matchMedia("(min-width:576px)").matches) {
    var carouselWidth = $('.carousel-inner')[0].scrollWidth;
    var cardWidth = $('.carousel-item').width();
  
    var scrollPositionPolitica = 0;
    var scrollPositionDeportes = 0;
    $('#politica-next').on('click', function() {
      if (scrollPositionPolitica < (carouselWidth - (cardWidth * 5))) {
        $('#politica-prev').prop('disabled', false);
        console.log('next');
        scrollPositionPolitica = scrollPositionPolitica + cardWidth;
        $('#carousel-inner-politica').animate({scrollLeft: scrollPositionPolitica}, 600)
      }
      if (scrollPositionPolitica >= (carouselWidth - (cardWidth * 5))){
        $('#politica-next').prop('disabled', true);
      }
    });
      
    $('#deportes-next').on('click', function() {
      if (scrollPositionDeportes < (carouselWidth - (cardWidth * 5))) {
        $('#deportes-prev').prop('disabled', false);
        console.log('next');
        scrollPositionDeportes = scrollPositionDeportes + cardWidth;
        $('#carousel-inner-deportes').animate({scrollLeft: scrollPositionDeportes}, 600)
      }
      if (scrollPositionDeportes >= (carouselWidth - (cardWidth * 5))){
        $('#deportes-next').prop('disabled', true);
      }
    });
  
    $('#politica-prev').on('click', function() {
      if (scrollPositionPolitica > 0) {
        $('#politica-next').prop('disabled', false);
        console.log('prev');
        scrollPositionPolitica = scrollPositionPolitica - cardWidth;
        $('#carousel-inner-politica').animate({scrollLeft: scrollPositionPolitica}, 600)
      } 
      if (scrollPositionPolitica == 0) {
        $('#politica-prev').prop('disabled', true);
      }
    });
    $('#deportes-prev').on('click', function() {
      if (scrollPositionDeportes > 0) {
        $('#deportes-next').prop('disabled', false);
        console.log('prev');
        scrollPositionDeportes = scrollPositionDeportes - cardWidth;
        $('#carousel-inner-deportes').animate({scrollLeft: scrollPositionDeportes}, 600)
      }
      if (scrollPositionDeportes == 0) {
        $('#deportes-prev').prop('disabled', true);
      }
    });
  }
  else{
    $(CarruselDeportes).addClass('slide');
  }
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
if (document.querySelector('.history-button'))
{
document.addEventListener("DOMContentLoaded", () => {
  const deleteAccountOverlay = document.getElementById("deleteAccountOverlay");
  const closeDeleteAccountPopup = document.getElementById("closePopup");
  const deleteAccountBtn = document.getElementById("deleteAccountBtn");
  const cancelDeleteBtn = document.getElementById("cancelDeleteBtn");
  const alertaError = document.getElementById("alertaborrarcuenta"); 

  
  deleteAccountBtn.addEventListener("click", () => {
      deleteAccountOverlay.classList.add("show");
  });

  
  closeDeleteAccountPopup.addEventListener("click", () => {
      deleteAccountOverlay.classList.remove("show");
      alertaError.classList.remove("show"); 
  });

  
  cancelDeleteBtn.addEventListener("click", () => {
      deleteAccountOverlay.classList.remove("show");
      alertaError.classList.remove("show"); 
  });

 
  const deleteAccountForm = document.getElementById("deleteAccountForm");

  deleteAccountForm.addEventListener("submit", (e) => {
      e.preventDefault();

      const confirmacion = document.querySelector('input[name="confirmacion"]').value.trim();

      
      if (confirmacion.toLowerCase() !== "delete") {
          alertaError.classList.add("show");
          return;
      }

      alertaError.classList.remove("show");

      
      fetch('/Usuario/EliminarCuenta', {
          method: 'POST',
          body: new FormData(deleteAccountForm),
      })
          .then(response => response.json())
          .then(data => {
              if (data.sePudoCambiar) {
                  deleteAccountOverlay.classList.remove("show");
                  const deletedAccountOverlay = document.getElementById("deletedAccountOverlay");
                  deletedAccountOverlay.classList.add("show"); 
              } else {
                  alertaError.textContent = data.message || "Ocurrió un error desconocido.";
                  alertaError.classList.add("show");
              }
          })
          .catch(error => {
              console.error('Error al eliminar la cuenta:', error);
              alertaError.textContent = "Hubo un problema al procesar tu solicitud.";
              alertaError.classList.add("show");
          });
  });

  
  deleteAccountOverlay.addEventListener("click", (e) => {
      if (e.target === deleteAccountOverlay) {
          deleteAccountOverlay.classList.remove("show");
          alertaError.classList.remove("show"); 
      }
  });

  document.addEventListener("keydown", (e) => {
      if (e.key === "Escape") {
          deleteAccountOverlay.classList.remove("show");
          alertaError.classList.remove("show"); 
      }
  });
});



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
        popupOverlay.classList.remove("show");
      });
  
      
      popupOverlay.addEventListener("click", (e) => {
        if (e.target === popupOverlay) {
          popupOverlay.classList.remove("show");
        }
      });
  
      
      document.addEventListener("keydown", (e) => {
        if (e.key === "Escape") {
          popupOverlay.classList.remove("show");
        }
      });
      
      botonCancelar.addEventListener("click", () => {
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
          popupOverlay.classList.remove("show"); 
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



document.getElementById("popupExito").addEventListener("click", (e) => {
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


}

/*INICIO DE SESIÓN - DETECCIÓN CONTRASEÑA INCORRECTA*/
if (document.querySelector('.alertasesion'))
{
  document.getElementById("forminiciosesion").addEventListener("submit", function (event) {
    event.preventDefault();

    let forminiciosesion = document.getElementById("forminiciosesion");
    let alerta = document.getElementById("alertacontraseñasesion");
    
    fetch('/Usuario/AccederCuenta', {
      method: 'POST',
      body: new FormData(forminiciosesion),
  })
      .then(response => response.json())
      .then(data => {
          if (data.sePudoAcceder) {
              window.location.href="/home/Index";
          } else {
            alerta.classList.add("show");  
          }
      })
      .catch((error) => {
          console.error("Error al intentar iniciar sesión:", error);
      });
  });
}

/*REGISTRARSE CONTRASEÑAS NO COINCIDENTES*/
document.getElementById("formregistrarse").addEventListener("submit", function (event) {
  const confirmacion = document.querySelector('input[name="contraseña"]').value.trim();
  const confirmacionContraseña = document.querySelector('input[name="contraseñaconfirmar"]').value.trim();
  const alertaContraseñaRegistrarse = document.getElementById("alertacontraseñaregistrarse");
  let formRegistrarse = document.getElementById("formregistrarse");
  event.preventDefault();
  if (confirmacion != confirmacionContraseña)
  {
    alertaContraseñaRegistrarse.classList.add("show");
    console.log("las contraseñas no coinciden");
  }
  else
  {
    fetch('/Usuario/CrearCuenta', {
      method: 'POST',
      body: new FormData(formRegistrarse),
  })
      .then(response => response.json())
      .then(data => {
          if (data.sePudoAcceder) {
            window.location.href="/home/Index";
          } else {
            alertaContraseñaRegistrarse.classList.add("show");  
          }
      })
      .catch((error) => {
          console.error("Error al intentar iniciar sesión:", error);
      });
  }
})


//GRÁFICOS EN RESULTADOS NOTICIA
function generarGraficos() {
  document.querySelectorAll('.resultadosPieChart').forEach((chartElement) => {
    const rojo = parseInt(chartElement.dataset.rojo, 10);
    const verde = parseInt(chartElement.dataset.verde, 10);

    
    const canvas = document.createElement('canvas');
    chartElement.appendChild(canvas);

    
    new Chart(canvas, {
      type: 'doughnut',
      data: {
        labels: ['Rojo', 'Verde'],
        datasets: [
          {
            data: [rojo, verde],
            backgroundColor: ['#ff4500', '#32cd32'],
            borderWidth: 1,
          },
        ],
      },
      options: {
        responsive: true,
        maintainAspectRatio: true,
        plugins: {
          legend: {
            display: false,
          },
        },
      },
    });
  });
}


window.onload = generarGraficos;

import { GoogleGenAI } from "@google/genai";
  const ai = new GoogleGenAI({ apiKey: "AIzaSyCv0dIlv7-MYpEhso51zCBFhMQL88bfZmI" });
  async function main() {
    const response = await ai.models.generateContent({
      model: "gemini-2.0-flash",
      contents: "Explain how AI works",
    });
    console.log(response.text);
  }
  await main();

