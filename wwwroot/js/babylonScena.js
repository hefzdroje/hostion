window.babylonApp = {
    scene: null,
    engine: null,

    initScena: function (canvasId) {
        const canvas = document.getElementById(canvasId);
        this.engine = new BABYLON.Engine(canvas, true);
        this.scene = new BABYLON.Scene(this.engine);

        // Kamera a základní osvětlení
        const camera = new BABYLON.ArcRotateCamera("camera", -Math.PI / 2, Math.PI / 2.5, 10, BABYLON.Vector3.Zero(), this.scene);
        camera.attachControl(canvas, true);
        new BABYLON.HemisphericLight("light", new BABYLON.Vector3(0, 1, 0), this.scene);

        this.engine.runRenderLoop(() => {
            this.scene.render();
        });
    },

    nactiStlModel: async function (blobUrl) {
        if (!this.scene) return;

        // Rozdělení celé URL (např. https://windows.net)
        // na základní URL a název souboru, jak to vyžaduje Babylon.js
        const lastSlashIndex = blobUrl.lastIndexOf("/");
        const rootUrl = blobUrl.substring(0, lastSlashIndex + 1);
        const fileName = blobUrl.substring(lastSlashIndex + 1);

        // Volitelně: odstranění předchozího modelu ze scény před načtením nového
        this.scene.meshes.forEach(m => m.dispose());

        try {
            // Načtení .stl z Azure Blob Storage
            const result = await BABYLON.SceneLoader.ImportMeshAsync("", rootUrl, fileName, this.scene);
            
            // Vycentrování nebo spuštění animace na načteném modelu
            const modelMesh = result.meshes[0];
            if (modelMesh) {
                // Příklad jednoduché rotace jako animace
                this.scene.registerBeforeRender(() => {
                    modelMesh.rotation.y += 0.01;
                });
            }
        } catch (error) {
            console.error("Chyba při načítání STL do Babylon.js:", error);
        }
    }
};
