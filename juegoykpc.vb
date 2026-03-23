<!DOCTYPE html>
<html>
    <head>
        <meta charset="utf-8" />
        <title>Algoritmo piedra, papel o tijera</title>
        <script>
            // OBTENIENDO LA ELECCIÓN DEL JUGADOR
            let eleccionDelJugador = prompt("Elige: 1 para 🥌, 2 para 📄, 3 para ✂️");

            // INFORMANDO LA ELECCIÓN DEL JUGADOR
            if (eleccionDelJugador == 1) {
                alert("Elegiste 🥌");
            } 
            else if (eleccionDelJugador == 2) {
                alert("Elegiste 📄");
            } 
            else if (eleccionDelJugador == 3) {
                alert("Elegiste ✂️");
            } 
            else {
                alert("Elegiste otra cosa, así no puedes jugar 😣");
            }

            // OBTENIENDO LA ELECCIÓN DEL COMPUTADOR (ALEATORIA)
            // Math.random() genera un decimal, lo multiplicamos por 3 y redondeamos hacia abajo.
            // Sumamos 1 para que el rango sea de 1 a 3.
            let eleccionDelComputador = Math.floor(Math.random() * 3) + 1;
			
            // INFORMANDO LA ELECCION DEL COMPUTADOR
            if (eleccionDelComputador == 1) {
                alert("La computadora eligió 🥌");
            } 
            else if (eleccionDelComputador == 2) {
                alert("La computadora eligió 📄");
            } 
            else if (eleccionDelComputador == 3) {
                alert("La computadora eligió ✂️");
            } 
            else {
                alert("Cometí un error programando la elección del computador 🙃");
            }
			
            // DECIDIENDO EL GANADOR
            if (eleccionDelJugador == eleccionDelComputador) {
                alert("¡EMPATE! 🤼");
            }
            else if (eleccionDelJugador == 1 && eleccionDelComputador == 3) {
                alert("¡GANASTE! 🥳");
            }
            else if (eleccionDelJugador == 2 && eleccionDelComputador == 1) {
                alert("¡GANASTE! 🥳");
            }
            else if (eleccionDelJugador == 3 && eleccionDelComputador == 2) {
                alert("¡GANASTE! 🥳");
            }
            else {
                alert("PERDISTE... 😢");
            }
        </script>
    </head>
    <body>
        <h1>Piedra, papel o tijera</h1>
    </body>
</html>