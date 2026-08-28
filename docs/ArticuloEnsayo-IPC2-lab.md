

# CHAPIN WARRIORS: SISTEMA DE CONTROL DE MISIONES MEDIANTE ESTRUCTURAS DE DATOS Y PROGRAMACIÓN ORIENTADA A OBJETOS

**Carné:** 202505018  
**Nombre:** Angee Ximena Chojolán Oliva  

---

## Resumen
El presente ensayo describe el desarrollo de **Chapin Warriors**, un sistema de control de misiones implementado para gestionar ciudades, robots y diferentes objetivos a partir de archivos de configuración XML. El proyecto integra programación orientada a objetos y Tipos de Datos Abstractos (TDA) desarrollados específicamente para almacenar y manipular la información del sistema. 

La aplicación permite cargar configuraciones, seleccionar ciudades, robots, puntos de entrada y objetivos, así como ejecutar misiones de rescate y extracción de recursos. Para encontrar rutas válidas se implementó un algoritmo de búsqueda que considera las características de cada robot y las restricciones presentes en las ciudades. Además, se desarrolló una interfaz gráfica que permite visualizar el mapa y representar gráficamente las rutas obtenidas. Graphviz se utiliza para generar reportes visuales de las misiones realizadas. Como resultado, se obtiene un sistema capaz de interpretar configuraciones, actualizar información repetida, ejecutar misiones y presentar sus resultados de manera gráfica y comprensible.

**Palabras clave:** TDA, POO, XML, Graphviz, rutas.

---

## Abstract
This essay describes the development of **Chapin Warriors**, a mission control system implemented to manage cities, robots, and various objectives using XML configuration files. The project integrates object-oriented programming and Abstract Data Types (ADTs) specifically developed to store and manipulate system information. 

The application allows users to load configurations, select cities, robots, entry points, and objectives, as well as execute rescue and resource extraction missions. To find valid routes, a search algorithm was implemented that considers the characteristics of each robot and the constraints present in the cities. Additionally, a graphical interface was developed to visualize the map and graphically represent the obtained routes. Graphviz is used to generate visual reports of the missions performed. The result is a system capable of interpreting configurations, updating repeated information, executing missions, and presenting its results in a clear and graphical manner.

**Keywords:** TDA, OOP, XML, Graphviz, routes.

---

## Introducción
El desarrollo de sistemas capaces de procesar información estructurada y tomar decisiones mediante algoritmos constituye una parte importante de la formación en ingeniería en sistemas. Chapin Warriors plantea la creación de un sistema de control capaz de interpretar archivos XML que contienen ciudades, robots y elementos necesarios para ejecutar diferentes misiones.

El proyecto permite analizar cómo las estructuras de datos y la programación orientada a objetos pueden combinarse para resolver problemas de búsqueda de rutas. Además, incorpora una interfaz gráfica y Graphviz para facilitar la visualización de las ciudades y los resultados.

El propósito de este ensayo es explicar las principales decisiones técnicas utilizadas en el desarrollo del sistema, así como analizar la importancia de los TDA, la búsqueda de rutas, la programación orientada a objetos y la representación gráfica de los resultados.

---

## Desarrollo del tema
El proyecto Chapin Warriors consiste en el desarrollo de un sistema de control de misiones para robots que se desplazan dentro de diferentes ciudades. La información de las ciudades, robots, entradas, civiles, recursos y obstáculos se obtiene mediante archivos de configuración en formato XML, los cuales son procesados por el sistema para cargar la información necesaria para ejecutar las misiones.

La ciudad se representa mediante una **matriz enlazada**, donde cada celda contiene información sobre los elementos que se encuentran en ella. Esta representación permite identificar espacios libres, obstáculos, unidades militares, civiles, recursos y entradas. A partir de esta información, el sistema puede determinar qué posiciones pueden ser recorridas por cada tipo de robot.

Para administrar la información y realizar las operaciones del sistema se implementaron diferentes estructuras de datos, entre ellas:
- Listas enlazadas
- Pilas
- Colas

Estas estructuras permiten almacenar y recorrer los elementos de manera organizada y forman parte importante del funcionamiento interno del proyecto.

Uno de los componentes principales es la **búsqueda de rutas**. El sistema recibe una entrada, un objetivo y un robot determinado, y busca un recorrido válido entre ambos puntos. Durante este proceso se verifican las condiciones de cada celda y las capacidades del robot:
- En el caso de las **misiones de rescate**, el objetivo corresponde a un civil.
- En las **misiones de extracción**, corresponde a un recurso.

Además, los robots pueden tener diferentes características que afectan las celdas por las que pueden transitar.

El proyecto también cuenta con una **interfaz gráfica**, mediante la cual el usuario puede cargar el archivo XML, consultar las ciudades y robots disponibles, seleccionar los elementos de una misión y ejecutarla. La ciudad puede visualizarse de manera gráfica dentro de la misma interfaz, facilitando la interpretación del mapa y de los elementos que lo componen.

Después de ejecutar una misión, el sistema permite visualizar la ruta recorrida por el robot sobre la representación gráfica de la ciudad. Esto permite observar de forma más clara el desplazamiento desde la entrada hasta el objetivo y comprobar el resultado de la búsqueda.

Finalmente, se incorpora **Graphviz** para generar una representación gráfica y un reporte de la ciudad y de la ruta obtenida. De esta manera, el proyecto integra la carga de información, el manejo de estructuras de datos, la búsqueda de rutas, la ejecución de misiones, la visualización gráfica y la generación de reportes en una sola aplicación.

---

## Conclusiones
1. El desarrollo de Chapin Warriors permitió integrar programación orientada a objetos y estructuras de datos propias para resolver un problema de búsqueda de rutas y ejecución de misiones. El uso de TDA como listas, pilas y estructuras enlazadas permitió almacenar y procesar la información sin depender de las estructuras nativas prohibidas por el proyecto.
2. La implementación de diferentes tipos de robots permitió aplicar reglas específicas para cada misión. En particular, el *ChapinFighter* incorpora el manejo de capacidad de combate para determinar si puede atravesar unidades militares durante una misión de extracción.
3. La incorporación de una interfaz gráfica y Graphviz mejora considerablemente la presentación de los resultados, ya que permite visualizar la ciudad, los elementos que contiene y el recorrido realizado. Esto facilita la comprensión del funcionamiento del sistema y cumple con el requerimiento de presentar gráficamente las misiones.

---

## Referencias bibliográficas
* Universidad de San Carlos de Guatemala. (2026). *Proyecto 1 IPC2 - Sistema de control de misiones Chapin Warriors*.
* Mano, M. M. *Lógica digital y diseño de computadores*. McGraw-Hill.