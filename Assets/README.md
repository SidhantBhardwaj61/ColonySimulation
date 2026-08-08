# Colony Survival Simulation



A small Unity-based colony survival simulation created as part of an internship assignment.



The simulation loads population and resource-consumption values from JSON configuration files and advances the colony one day at a time. Food and water reserves decrease based on the number of villagers and their daily consumption rates.



### How to Open and Run



**Unity Version: 6000.3.2f1**



1\. Clone or download this repository.

2\. Open the project using Unity Hub.

3\. Open the sample scene containing the `GameManager` and ColonyCanvas.

4\. Press Play button in the Unity Editor.

5\. The simulation automatically advances according to the configured day timer.



The initial population and resource values can be changed through the JSON files located in: Assets/Resources/



\* `population.json`

\* `consumption.json`



### Configuration Values



The assignment materials did not provide population or consumption values, so example values were chosen for this implementation.



| Parameter                              | Value |

| -------------------------------------- | ----: |

| Villager count                         |    10 |

| Initial food                           |   100 |

| Initial water                          |   100 |

| Food consumption per villager per day  |     2 |

| Water consumption per villager per day |     3 |



#### Source



These are \*\*example values chosen specifically for the assignment/demo\*\* and are not intended to represent real-world population or resource-consumption data.



The values were selected to keep the simulation simple and to make resource depletion and the starvation state easy to observe during testing and the demo video.



### Running the Unit Tests



The project contains Edit Mode unit tests for the `ColonySimulation` logic.



To run them:



1\. Open the project in Unity.

2\. Open \*\*Window → General → Test Runner\*\*.

3\. Select the \*\*Edit Mode\*\* tests.

4\. Run `ColonySimulationTests`.



The tests verify:



\* Correct food consumption after advancing a day.

\* Correct water consumption after advancing a day.

\* Correct starvation detection when a resource reaches zero.



All tests should pass with a green check mark.



### Architecture



The project separates the simulation logic from Unity-specific code.

##### 

##### JSON Configuration

##### &#x20;      ↓

##### &#x20;  JsonLoader

##### &#x20;      ↓

##### ColonySimulation

##### &#x20;      ↓

##### &#x20;  GameManager

##### &#x20;      ↓

##### &#x20;  UIManager

##### &#x20;      ↓

##### &#x20;TextMeshPro UI





#### ColonySimulation



`ColonySimulation` is a plain C# class and contains the core simulation logic.



It is responsible for:



\* Tracking the current day.

\* Tracking food and water.

\* Calculating daily consumption.

\* Advancing the simulation.

\* Calculating remaining resource days.

\* Detecting starvation.



The simulation class does not inherit from `MonoBehaviour` and does not reference `UnityEngine`.



#### GameManager



`GameManager` acts as the bridge between the Unity application and the simulation.



It:



\* Loads the JSON configuration.

\* Creates the `ColonySimulation`.

\* Advances the simulation using a timer.

\* Notifies other systems when a day has advanced.



#### UIManager



`UIManager` handles the presentation layer.



It reads the current simulation values from `GameManager` and updates the TextMeshPro UI accordingly.



The starvation message is displayed when the simulation reports that the colony is starving.



### AI tools used



AI Tool: ChatGPT



AI assistance was used during development for specific parts of the project.



#### AI-assisted work



\* Assistance with loading and deserializing JSON configuration files in Unity.

\* Assistance with writing the automated unit tests.

\* Assistance with debugging implementation issues.



### My contribution



I implemented and integrated the project in Unity, including the ColonySimulation, GameManager, UIManager, Unity scene setup, UI connections, JSON configuration files, testing setup, and final integration.



I reviewed, tested, modified, and debugged the AI-assisted code to make sure it worked correctly with the rest of the project.



### Decisions \& Trade-offs



#### JSON configuration



The population and consumption values are stored in separate JSON files so that configuration values can be changed without modifying the simulation logic.



#### Separation of simulation logic



The core simulation is implemented as a plain C# class rather than a `MonoBehaviour`. This keeps the simulation logic independent from Unity-specific systems and allows it to be tested using Edit Mode unit tests.



#### GameManager and UIManager



The `GameManager` handles the simulation lifecycle and acts as the bridge between Unity and the simulation. The `UIManager` is responsible for displaying simulation information.



#### Singleton GameManager



The `GameManager` is implemented as a singleton so that the UI can access the active simulation manager without requiring a direct Inspector reference.



#### Scope



The implementation was kept intentionally simple and focused on the requirements of the assignment rather than adding unnecessary gameplay systems or features.



