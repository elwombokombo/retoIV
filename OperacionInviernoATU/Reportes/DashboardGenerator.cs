using OperativoInviernoATU.Metrics;

namespace OperativoInviernoATU.Reportes;

public static class DashboardGenerator
{
    public static void Generate(TestMetrics m)
    {
        Directory.CreateDirectory("Reportes");

        string ciudadesLabels = string.Join(",",
            m.Cities.Keys.Select(x => $"'{x}'"));

        string ciudadesValores = string.Join(",",
            m.Cities.Values);

        string latencias = string.Join(",",
            m.Latencies.Select(x =>
                x.ToString("F2",
                System.Globalization.CultureInfo.InvariantCulture)));

        string html = $@"
<!DOCTYPE html>

<html lang='es'>

<head>

<meta charset='UTF-8'>

<title>Dashboard Operativo Invierno ATU</title>

<script src='https://cdn.jsdelivr.net/npm/chart.js'></script>

<style>

body{{
background:#f4f6f9;
font-family:Segoe UI;
margin:30px;
}}

h1{{
text-align:center;
}}

.cards{{
display:flex;
gap:20px;
margin-bottom:40px;
justify-content:center;
flex-wrap:wrap;
}}

.card{{
background:white;
padding:20px;
border-radius:15px;
width:220px;
text-align:center;
box-shadow:0 5px 15px rgba(0,0,0,.15);
}}

.numero{{
font-size:34px;
font-weight:bold;
color:#1976d2;
}}

.grid{{
display:grid;
grid-template-columns:1fr 1fr;
gap:40px;
}}

canvas{{
background:white;
padding:20px;
border-radius:15px;
box-shadow:0 5px 15px rgba(0,0,0,.15);
}}

</style>

</head>


<body>


<h1>Operación Invierno - Dashboard ATU</h1>


<div class='cards'>


<div class='card'>
<div class='numero'>{m.TotalRequests}</div>
Total Requests
</div>


<div class='card'>
<div class='numero'>{m.Success}</div>
Exitosas
</div>


<div class='card'>
<div class='numero'>{m.Failures}</div>
Fallidas
</div>


<div class='card'>
<div class='numero'>{m.AverageLatency:F2} ms</div>
Latencia Media
</div>


<div class='card'>
<div class='numero'>{m.P95Latency:F2} ms</div>
P95
</div>


</div>



<div class='grid'>


<canvas id='ciudades'></canvas>

<canvas id='resultado'></canvas>

<canvas id='latencia'></canvas>


</div>



<script>


// Consultas por ciudad

new Chart(
document.getElementById('ciudades'),
{{

type:'bar',

data:{{
labels:[{ciudadesLabels}],

datasets:[{{
label:'Consultas realizadas',

data:[{ciudadesValores}]
}}]

}},

options:{{
plugins:{{
title:{{
display:true,
text:'Consultas por ciudad'
}}
}}
}}

}}


);



// Exitosas vs fallidas

new Chart(
document.getElementById('resultado'),
{{

type:'doughnut',

data:{{
labels:['Exitosas','Fallidas'],

datasets:[{{

data:[
{m.Success},
{m.Failures}
]

}}]

}}

}}

);



// Latencia

new Chart(
document.getElementById('latencia'),
{{

type:'line',

data:{{
labels:Array.from(
{{length:{m.Latencies.Count}}},
(_,i)=>i+1
),

datasets:[{{

label:'Tiempo respuesta (ms)',

data:[{latencias}],

fill:false,

tension:.3

}}]

}},

options:{{
plugins:{{
title:{{
display:true,
text:'Evolución de latencia'
}}
}}
}}

}}

);


</script>


</body>

</html>
";


        File.WriteAllText(
            "Reportes/dashboard.html",
            html);


        Console.WriteLine();
        Console.WriteLine("Dashboard generado correctamente.");
        Console.WriteLine("Abrir:");
        Console.WriteLine(Path.GetFullPath("Reportes/dashboard.html"));
    }
}