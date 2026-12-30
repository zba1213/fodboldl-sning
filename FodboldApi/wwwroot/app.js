const app = Vue.createApp({
    data() {
        return {
            players: [
                { "id": 1, "name": "Harry Kane", "country": "England", "shirtNumber": 9 },
                { "id": 2, "name": "Erling Haaland", "country": "Norge", "shirtNumber": 9 },
                { "id": 3, "name": "Lamine Yamal", "country": "Spanien", "shirtNumber": 10 },
                { "id": 4, "name": "Luis Diaz", "country": "Colombia", "shirtNumber": 7 }
            ],
            nextId: 5,
            showPlayers: false,
            newName: "",
            newCountry: "",
            newShirtNumber: "",
            message: ""
        };
    },
    methods: {
        addPlayer() {
            if (!this.newName.trim() || !this.newCountry.trim() ||
                !Number.isInteger(this.newShirtNumber) || this.newShirtNumber < 1) {
                this.message = "Udfyld navn og land, og vælg et positivt heltal som trøjenummer.";
                return;
            }
            this.players.push({
                id: this.nextId,
                name: this.newName.trim(),
                country: this.newCountry.trim(),
                shirtNumber: this.newShirtNumber
            });
            this.nextId++;
            this.newName = "";
            this.newCountry = "";
            this.newShirtNumber = "";
            this.showPlayers = true;
            this.message = "Spilleren er tilføjet.";
        },
        deletePlayer(id) {
            this.players = this.players.filter(player => player.id !== id);
            this.message = "Spilleren er slettet.";
        }
    }
});

app.component("player-card", {
    props: ["player"],
    template: `
        <article class="player-card">
            <h3>{{ player.name }}</h3>
            <p>Id: {{ player.id }}</p>
            <p>Land: {{ player.country }}</p>
            <p>Trøjenummer: {{ player.shirtNumber }}</p>
        </article>
    `
});

app.mount("#app");
