const express = require('express');
const app = express();
const port = 5000;

app.use(express.json());

let lastJson = {};

app.get('/quests', (req, res) => {
    res.json(lastJson);
});

app.post('/quests', (req, res) => {
    lastJson = req.body;      
    console.log("Received JSON:");
    console.log(lastJson);
    res.json({ status: 'received' });
});

app.listen(port, () => {
    console.log(`Minimal API running at http://localhost:${port}`)
});