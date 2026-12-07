Second part of a College course exercices about Geometric Modeling.

→ Repository can be imported to Unity.

→ Logic behind code is generously commentated in each script.

**How to Use :**

- To import and read a .off file throught the project, first import it into the Entry Folder, then rename it "entry.off" like shown below. Voilà ! If your .off file is correctly formated, it should be read and has its Mesh generated on Runtime.
  
  <img width="514" height="127" alt="image" src="https://github.com/user-attachments/assets/31aa734e-abec-48ad-bf7c-651850844d49" />
  
  (There's already some other .off in the Entry folder if you want to try and read different ones. Just beware to only have one file named "entry.off" at a time to be sure to have the correct one read)

- You can truncate the Mesh by inputing how many triangles you want to cut off there in the inspector of the EntryMesh Object : (Only before Runtime, Mesh generates on Start)

  <img width="331" height="69" alt="image" src="https://github.com/user-attachments/assets/49e7a786-e3e4-4981-b9b0-31f97e550590" />

- On start, the Mesh (In its truncated version, if you inputed more than 0) will be exported as a new .off file named "output.off" located in the Output Folder. You then can put this file through the project again as en entry or visualize it in Meshlab to attest of the Mesh quality. (And the missing Triangles in the case it's truncated)
  
  <img width="330" height="165" alt="image" src="https://github.com/user-attachments/assets/9c415e40-9b29-4796-9cf8-5b306a653529" />
