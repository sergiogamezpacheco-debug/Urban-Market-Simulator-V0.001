# Urban Market Simulator

## Descripción del Proyecto

Urban Market Simulator es un juego de simulación y gestión criminal ambientado en una ciudad dividida en dos barrios enfrentados. Inspirado en juegos como Retro Rewind - Video Store Simulator y Schedule 1, el jugador comenzará controlando pequeños puestos en un rastro callejero mientras expande progresivamente el poder económico y social de su familia.

El juego mezcla:
- Simulación económica
- Gestión de negocios
- Control territorial
- Relaciones entre bandas
- Mercado negro
- Expansión de influencia
- Narrativa criminal y humor social

El objetivo será pasar de controlar un pequeño puesto de ropa en el rastro a dominar gran parte de la economía informal de la ciudad mediante negocios legales, sobornos, intimidación y operaciones clandestinas.

---

# Inspiraciones Principales

## Referencias jugables
- Schedule 1
- Retro Rewind - Video Store Simulator
- Drug Dealer Simulator
- GTA San Andreas (ambientación social)
- Cartel Tycoon
- Thief Simulator

## Elementos clave inspirados
- Gestión de stock y reposición
- Rutinas NPC
- Progresión de negocios
- Expansión territorial
- Economía dinámica
- Humor constante y personajes caricaturescos
- Sistema de reputación y respeto

---

# Premisa

La ciudad está dividida en dos barrios históricamente enfrentados.

El jugador pertenece a una familia gitana que controla parte del rastro y pequeños negocios informales del primer barrio. A medida que el jugador genera dinero y reputación, podrá:
- Comprar nuevos puestos
- Sobornar autoridades
- Contratar trabajadores
- Controlar zonas del mercado
- Expandir negocios
- Entrar en negocios ilegales
- Defenderse de la familia rival del segundo barrio

La guerra económica y territorial irá escalando progresivamente.

---

# Gameplay Principal

## Inicio del Juego
El jugador comienza:
- Con un puesto pequeño de ropa
- Poco dinero
- Influencia limitada
- Acceso reducido al barrio

## Gameplay Loop Inicial
1. Comprar mercancía
2. Reponer stock
3. Vender productos
4. Negociar precios
5. Expandir el puesto
6. Contratar ayuda
7. Ganar reputación

---
# Dirección de Personajes

## Estilo Visual de NPCs y Personajes

La apariencia de personajes debe inspirarse claramente en juegos como:

- Schedule 1
- Retro Rewind - Video Store Simulator

## Características del estilo
- Personajes estilizados pero semi-realistas
- Proporciones ligeramente caricaturescas
- Expresiones exageradas
- Animaciones con personalidad
- Apariencia visual memorable y humorística
- NPCs reconocibles rápidamente por silueta y vestimenta

## Objetivo visual
Evitar un realismo extremo.

El juego debe transmitir:
- ambiente de barrio
- humor
- personalidad exagerada
- sensación social viva

## Referencias artísticas
- Ropa urbana
- Moda callejera
- Mercadillos mediterráneos
- Estética de barrio humilde
- Mezcla de comedia y criminalidad

## NPCs
Cada NPC importante debe tener:
- personalidad visual propia
- forma de caminar característica
- expresiones faciales marcadas
- diálogo reconocible
- ropa distintiva

## Filosofía visual
El jugador debe reconocer inmediatamente:
- vendedores
- clientes
- pandilleros
- policías
- familiares rivales
- personajes importantes
---

# Sistemas Planeados

## Sistema de Rastros
- Puestos dinámicos
- Diferentes tipos de mercancía
- Economía fluctuante
- Clientes con preferencias
- Regateo

## Sistema de Territorios
- Zonas controladas
- Influencia por barrio
- Disputas entre familias
- Eventos aleatorios

## Sistema de Reputación
- Respeto en el barrio
- Miedo
- Influencia política
- Relación con NPCs

## Sistema de Negocios
### Negocios legales
- Ropa
- Electrónica
- Comida
- Segunda mano

### Negocios oscuros
- Contrabando
- Blanqueo
- Mercado negro
- Mercancía robada

## Sistema de NPCs
- Rutinas diarias
- Relaciones sociales
- Policías corruptos
- Pandillas rivales
- Comerciantes

## Sistema Policial
- Patrullas
- Sobornos
- Redadas
- Nivel de sospecha

---

# Tono del Juego

El juego tendrá:
- Humor constante
- Personajes exagerados
- Ambiente de barrio
- Situaciones absurdas
- Crítica social ligera
- Estética urbana mediterránea

El tono combinará:
- Simulación relajada
- Gestión empresarial
- Drama criminal
- Comedia callejera

---

# Estado Actual del Proyecto

## Implementado
- Movimiento básico del personaje
- Sistema de cámaras
- Primer tramo de ciudad
- Zona inicial del rastro

## Pendiente
- Sistema de economía
- Inventario
- IA NPC
- Gestión de puestos
- Sistema de territorios
- Guardado
- Rutinas NPC
- Sistema policial

---

# Arquitectura Planeada

## Estructura de Scripts

```text
Assets/
 ├── Scripts/
 │    ├── Core/
 │    ├── Player/
 │    ├── NPC/
 │    ├── Economy/
 │    ├── Market/
 │    ├── Territory/
 │    ├── Inventory/
 │    ├── Police/
 │    ├── UI/
 │    ├── SaveSystem/
 │    └── Dialogue/
