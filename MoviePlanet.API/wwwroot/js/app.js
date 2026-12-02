const loginForm = document.getElementById("loginForm");

if (loginForm) {
    loginForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;
        const message = document.getElementById("loginMessage");

        message.textContent = "Validando credenciales...";
        message.className = "mb-3 text-info";

        try {
            const response = await fetch("/api/Auth/login", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    email: email,
                    password: password
                })
            });

            const data = await response.json();

            if (!response.ok) {
                message.textContent =
                    data.message || "Correo o contraseña incorrectos.";

                message.className = "mb-3 text-danger";
                return;
            }

            sessionStorage.setItem("token", data.token);
            sessionStorage.setItem("email", data.email);

            window.location.href = "dashboard.html";

        } catch (error) {
            message.textContent = "No se pudo conectar con el servidor.";
            message.className = "mb-3 text-danger";

            console.error(error);
        }
    });
}


const registerForm = document.getElementById("registerForm");

if (registerForm) {
    registerForm.addEventListener("submit", async function (event) {
        event.preventDefault();

        const email = document.getElementById("email").value;
        const password = document.getElementById("password").value;
        const confirmPassword = document.getElementById("confirmPassword").value;
        const message = document.getElementById("registerMessage");

        if (password !== confirmPassword) {
            message.textContent = "Las contraseñas no coinciden.";
            message.className = "mb-3 text-danger";
            return;
        }

        message.textContent = "Registrando usuario...";
        message.className = "mb-3 text-info";

        try {
            const response = await fetch("/api/Auth/register", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    email: email,
                    password: password
                })
            });

            if (!response.ok) {
                const errorData = await response.json();

                const errors = errorData.errors;

                message.textContent = errors
                    ? Object.values(errors)
                        .flat()
                        .map(error => typeof error === "string"
                            ? error
                            : error.description || error.code)
                        .join(" ")
                    : errorData.message || "No se pudo crear la cuenta.";

                message.className = "mb-3 text-danger";
                return;
            }

            message.textContent =
                "¡Cuenta creada correctamente! Ya puedes iniciar sesión.";

            message.className = "mb-3 text-success";

            registerForm.reset();

        } catch (error) {
            message.textContent = "No se pudo conectar con el servidor.";
            message.className = "mb-3 text-danger";

            console.error(error);
        }
    });
}


const dashboardPage = document.getElementById("moviesTableBody");

if (dashboardPage) {
    const token = sessionStorage.getItem("token");

    if (!token) {
        window.location.replace("/");
    } else {
        document.getElementById("userEmail").textContent =
            sessionStorage.getItem("email") || "";

        let peliculasCache = [];
        let peliculaPendienteEliminar = null;

        const navLinks = document.querySelectorAll(".sidebar-link[data-view]");
        const viewResumen = document.getElementById("viewResumen");
        const viewCatalogo = document.getElementById("viewCatalogo");
        const pageTitle = document.getElementById("pageTitle");
        const pageSubtitle = document.getElementById("pageSubtitle");
        const goToCatalogBtn = document.getElementById("goToCatalogBtn");

        function cambiarVista(vista) {
            const esCatalogo = vista === "catalogo";

            viewResumen.classList.toggle("d-none", esCatalogo);
            viewCatalogo.classList.toggle("d-none", !esCatalogo);

            navLinks.forEach(link => {
                link.classList.toggle("active", link.dataset.view === vista);
            });

            if (esCatalogo) {
                pageTitle.textContent = "Catálogo";
                pageSubtitle.textContent = "Explora, filtra y administra todas tus películas.";
                window.history.replaceState(null, "", "#catalogo");
            } else {
                pageTitle.textContent = "Resumen";
                pageSubtitle.textContent = "Consulta el estado general de tu colección.";
                window.history.replaceState(null, "", "#resumen");
            }
        }

        navLinks.forEach(link => {
            link.addEventListener("click", (e) => {
                e.preventDefault();
                cambiarVista(link.dataset.view);
            });
        });

        if (goToCatalogBtn) {
            goToCatalogBtn.addEventListener("click", () => cambiarVista("catalogo"));
        }

        if (window.location.hash === "#catalogo") {
            cambiarVista("catalogo");
        }


        const movieModalBackdrop = document.getElementById("movieModalBackdrop");
        const movieForm = document.getElementById("movieForm");
        const movieModalTitle = document.getElementById("movieModalTitle");
        const movieFormMessage = document.getElementById("movieFormMessage");
        const openCreateBtns = document.querySelectorAll(".js-open-create-movie");
        const closeMovieBtn = document.getElementById("closeMovieModal");
        const cancelMovieBtn = document.getElementById("cancelMovieModal");

        const deleteModalBackdrop = document.getElementById("deleteModalBackdrop");
        const deleteMovieTitle = document.getElementById("deleteMovieTitle");
        const deleteModalMessage = document.getElementById("deleteModalMessage");
        const closeDeleteBtn = document.getElementById("closeDeleteModal");
        const cancelDeleteBtn = document.getElementById("cancelDeleteModal");
        const confirmDeleteBtn = document.getElementById("confirmDeleteButton");

        const catalogSearchInput = document.getElementById("catalogSearchInput");
        const catalogGenreFilter = document.getElementById("catalogGenreFilter");

        function abrirModalMovie(pelicula = null) {
            movieFormMessage.textContent = "";
            movieFormMessage.className = "mt-2";

            if (pelicula) {
                movieModalTitle.textContent = "Editar película";
                document.getElementById("movieId").value = pelicula.id ?? "";
                document.getElementById("movieTitulo").value = pelicula.titulo ?? "";
                document.getElementById("movieGenero").value = pelicula.genero ?? "";
                document.getElementById("movieFechaDeSalida").value = pelicula.fechaDeSalida ?? "";
                document.getElementById("movieDuracion").value = pelicula.duracion ?? "";
                document.getElementById("movieRating").value = pelicula.rating ?? "";
                document.getElementById("movieDescripcion").value = pelicula.descripcion ?? "";
            } else {
                movieModalTitle.textContent = "Nueva película";
                movieForm.reset();
                document.getElementById("movieId").value = "";
            }

            movieModalBackdrop.classList.add("is-open");
            movieModalBackdrop.setAttribute("aria-hidden", "false");
            document.getElementById("movieTitulo").focus();
        }

        function cerrarModalMovie() {
            movieModalBackdrop.classList.remove("is-open");
            movieModalBackdrop.setAttribute("aria-hidden", "true");
        }

        function abrirModalEliminar(pelicula) {
            peliculaPendienteEliminar = pelicula;
            deleteMovieTitle.textContent = pelicula.titulo || "esta película";
            deleteModalMessage.textContent = "";
            deleteModalMessage.className = "mt-2";
            deleteModalBackdrop.classList.add("is-open");
            deleteModalBackdrop.setAttribute("aria-hidden", "false");
        }

        function cerrarModalEliminar() {
            peliculaPendienteEliminar = null;
            deleteModalBackdrop.classList.remove("is-open");
            deleteModalBackdrop.setAttribute("aria-hidden", "true");
        }

        openCreateBtns.forEach(btn => {
            btn.addEventListener("click", () => abrirModalMovie(null));
        });

        closeMovieBtn.addEventListener("click", cerrarModalMovie);
        cancelMovieBtn.addEventListener("click", cerrarModalMovie);

        closeDeleteBtn.addEventListener("click", cerrarModalEliminar);
        cancelDeleteBtn.addEventListener("click", cerrarModalEliminar);

        movieModalBackdrop.addEventListener("click", (e) => {
            if (e.target === movieModalBackdrop) cerrarModalMovie();
        });

        deleteModalBackdrop.addEventListener("click", (e) => {
            if (e.target === deleteModalBackdrop) cerrarModalEliminar();
        });

        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape") {
                cerrarModalMovie();
                cerrarModalEliminar();
            }
        });

        function extraerErrorApi(errorData, fallback) {
            if (!errorData) return fallback;
            if (errorData.mensaje) return errorData.mensaje;
            if (errorData.message) return errorData.message;
            if (errorData.errors) {
                return Object.values(errorData.errors).flat().join(" ");
            }
            return fallback;
        }

        function crearFilaPelicula(pelicula, conAcciones) {
            const row = document.createElement("tr");

            const titleTd = document.createElement("td");
            titleTd.className = "movie-title-cell";
            titleTd.textContent = pelicula.titulo ?? "";

            if (pelicula.descripcion) {
                const descSpan = document.createElement("span");
                descSpan.className = "movie-desc-sub";
                descSpan.textContent = pelicula.descripcion;
                descSpan.title = pelicula.descripcion;
                titleTd.appendChild(descSpan);
            }
            row.appendChild(titleTd);

            const generoTd = document.createElement("td");
            generoTd.textContent = pelicula.genero ?? "";
            row.appendChild(generoTd);

            const anioTd = document.createElement("td");
            anioTd.className = "tabular-nums";
            anioTd.textContent = pelicula.fechaDeSalida ?? "";
            row.appendChild(anioTd);

            const duracionTd = document.createElement("td");
            duracionTd.className = "tabular-nums";
            duracionTd.textContent = `${pelicula.duracion ?? 0} min`;
            row.appendChild(duracionTd);

            const ratingTd = document.createElement("td");
            ratingTd.className = "tabular-nums";
            const ratingBadge = document.createElement("span");
            ratingBadge.className = "rating-pill";
            ratingBadge.textContent = pelicula.rating ?? "";
            ratingTd.appendChild(ratingBadge);
            row.appendChild(ratingTd);

            if (conAcciones) {
                const actionsTd = document.createElement("td");
                const actionGroup = document.createElement("div");
                actionGroup.className = "action-group";

                const editBtn = document.createElement("button");
                editBtn.type = "button";
                editBtn.className = "btn-ghost-sm";
                editBtn.textContent = "Editar";
                editBtn.addEventListener("click", () => abrirModalMovie(pelicula));

                const deleteBtn = document.createElement("button");
                deleteBtn.type = "button";
                deleteBtn.className = "btn-danger-sm";
                deleteBtn.textContent = "Eliminar";
                deleteBtn.addEventListener("click", () => abrirModalEliminar(pelicula));

                actionGroup.appendChild(editBtn);
                actionGroup.appendChild(deleteBtn);
                actionsTd.appendChild(actionGroup);
                row.appendChild(actionsTd);
            }

            return row;
        }

        function actualizarOpcionesGenero(peliculas) {
            const valorActual = catalogGenreFilter.value;
            const generos = [...new Set(
                peliculas
                    .map(p => (p.genero || "").trim())
                    .filter(Boolean)
            )].sort((a, b) => a.localeCompare(b, "es"));

            catalogGenreFilter.innerHTML = `<option value="">Todos los géneros</option>`;
            generos.forEach(genero => {
                const opt = document.createElement("option");
                opt.value = genero;
                opt.textContent = genero;
                catalogGenreFilter.appendChild(opt);
            });

            if (generos.includes(valorActual)) {
                catalogGenreFilter.value = valorActual;
            }
        }

        function renderizarResumen(peliculas) {
            const totalMovies = document.getElementById("totalMovies");
            const averageRating = document.getElementById("averageRating");
            const recentBody = document.getElementById("recentMoviesTableBody");

            totalMovies.textContent = peliculas.length;

            if (peliculas.length > 0) {
                const suma = peliculas.reduce((acc, p) => acc + (Number(p.rating) || 0), 0);
                averageRating.textContent = (suma / peliculas.length).toFixed(1);
            } else {
                averageRating.textContent = "—";
            }

            recentBody.replaceChildren();

            if (peliculas.length === 0) {
                recentBody.innerHTML = `
                    <tr>
                        <td colspan="5" class="text-center" style="color: var(--text-secondary);">
                            Todavía no tienes películas registradas. Usa "+ Nueva película" para agregar la primera.
                        </td>
                    </tr>`;
                return;
            }

            peliculas.slice(-5).reverse().forEach(pelicula => {
                recentBody.appendChild(crearFilaPelicula(pelicula, false));
            });
        }

        function renderizarCatalogoCompleto() {
            const tableBody = document.getElementById("moviesTableBody");
            const catalogCountLabel = document.getElementById("catalogCountLabel");
            const texto = (catalogSearchInput.value || "").trim().toLowerCase();
            const generoSeleccionado = catalogGenreFilter.value;

            const filtradas = peliculasCache.filter(p => {
                const coincideTexto = !texto ||
                    (p.titulo || "").toLowerCase().includes(texto) ||
                    (p.descripcion || "").toLowerCase().includes(texto);
                const coincideGenero = !generoSeleccionado ||
                    (p.genero || "").trim() === generoSeleccionado;
                return coincideTexto && coincideGenero;
            });

            catalogCountLabel.textContent =
                `Mostrando ${filtradas.length} de ${peliculasCache.length} películas`;

            tableBody.replaceChildren();

            if (peliculasCache.length === 0) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="6" class="text-center" style="color: var(--text-secondary);">
                            Todavía no tienes películas registradas.
                        </td>
                    </tr>`;
                return;
            }

            if (filtradas.length === 0) {
                tableBody.innerHTML = `
                    <tr>
                        <td colspan="6" class="text-center" style="color: var(--text-secondary);">
                            No hay películas que coincidan con tu búsqueda.
                        </td>
                    </tr>`;
                return;
            }

            filtradas.forEach(pelicula => {
                tableBody.appendChild(crearFilaPelicula(pelicula, true));
            });
        }

        catalogSearchInput.addEventListener("input", renderizarCatalogoCompleto);
        catalogGenreFilter.addEventListener("change", renderizarCatalogoCompleto);

        async function cargarPeliculas(authToken) {
            const tableBody = document.getElementById("moviesTableBody");
            const recentBody = document.getElementById("recentMoviesTableBody");
            const message = document.getElementById("moviesMessage");

            message.textContent = "";
            message.className = "";

            try {
                const response = await fetch("/api/Peliculas", {
                    headers: {
                        "Authorization": `Bearer ${authToken}`
                    }
                });

                if (response.status === 401) {
                    sessionStorage.clear();
                    window.location.replace("/");
                    return;
                }

                const data = await response.json().catch(() => null);

                if (!response.ok) {
                    throw new Error(
                        data?.message || data?.mensaje || "No se pudieron cargar las películas."
                    );
                }

                peliculasCache = Array.isArray(data) ? data : (data?.peliculas ?? []);
                actualizarOpcionesGenero(peliculasCache);
                renderizarResumen(peliculasCache);
                renderizarCatalogoCompleto();

            } catch (error) {
                const errorHtml = `
                    <tr>
                        <td colspan="6" class="text-center" style="color: var(--text-secondary);">
                            No se pudo cargar el catálogo.
                        </td>
                    </tr>`;
                tableBody.innerHTML = errorHtml;
                recentBody.innerHTML = errorHtml.replace('colspan="6"', 'colspan="5"');
                message.textContent = error.message;
                message.className = "text-danger mt-3";
                console.error(error);
            }
        }

        movieForm.addEventListener("submit", async function (event) {
            event.preventDefault();

            const idValue = document.getElementById("movieId").value;
            const isEdit = Boolean(idValue);

            const payload = {
                titulo: document.getElementById("movieTitulo").value.trim(),
                genero: document.getElementById("movieGenero").value.trim(),
                fechaDeSalida: parseInt(document.getElementById("movieFechaDeSalida").value, 10),
                duracion: parseInt(document.getElementById("movieDuracion").value, 10),
                rating: parseFloat(document.getElementById("movieRating").value),
                descripcion: document.getElementById("movieDescripcion").value.trim()
            };

            if (isEdit) {
                payload.id = parseInt(idValue, 10);
            }

            movieFormMessage.textContent = isEdit ? "Guardando cambios..." : "Creando película...";
            movieFormMessage.className = "mt-2 text-info";

            try {
                const url = isEdit ? `/api/Peliculas/${payload.id}` : "/api/Peliculas";
                const method = isEdit ? "PUT" : "POST";

                const response = await fetch(url, {
                    method: method,
                    headers: {
                        "Content-Type": "application/json",
                        "Authorization": `Bearer ${token}`
                    },
                    body: JSON.stringify(payload)
                });

                if (response.status === 401) {
                    sessionStorage.clear();
                    window.location.replace("/");
                    return;
                }

                if (!response.ok) {
                    let errorData = null;
                    try {
                        errorData = await response.json();
                    } catch (_) { }
                    movieFormMessage.textContent = extraerErrorApi(
                        errorData,
                        isEdit ? "No se pudo actualizar la película." : "No se pudo crear la película."
                    );
                    movieFormMessage.className = "mt-2 text-danger";
                    return;
                }

                cerrarModalMovie();
                await cargarPeliculas(token);

            } catch (error) {
                movieFormMessage.textContent = "No se pudo conectar con el servidor.";
                movieFormMessage.className = "mt-2 text-danger";
                console.error(error);
            }
        });

        confirmDeleteBtn.addEventListener("click", async function () {
            if (!peliculaPendienteEliminar) return;

            const id = peliculaPendienteEliminar.id;
            deleteModalMessage.textContent = "Eliminando...";
            deleteModalMessage.className = "mt-2 text-info";

            try {
                const response = await fetch(`/api/Peliculas/${id}`, {
                    method: "DELETE",
                    headers: {
                        "Authorization": `Bearer ${token}`
                    }
                });

                if (response.status === 401) {
                    sessionStorage.clear();
                    window.location.replace("/");
                    return;
                }

                if (!response.ok) {
                    let errorData = null;
                    try {
                        errorData = await response.json();
                    } catch (_) { }
                    deleteModalMessage.textContent = extraerErrorApi(
                        errorData,
                        "No se pudo eliminar la película."
                    );
                    deleteModalMessage.className = "mt-2 text-danger";
                    return;
                }

                cerrarModalEliminar();
                await cargarPeliculas(token);

            } catch (error) {
                deleteModalMessage.textContent = "No se pudo conectar con el servidor.";
                deleteModalMessage.className = "mt-2 text-danger";
                console.error(error);
            }
        });

        cargarPeliculas(token);
    }
}


const logoutButton = document.getElementById("logoutButton");

if (logoutButton) {
    logoutButton.addEventListener("click", () => {
        sessionStorage.clear();
        window.location.replace("/");
    });
}