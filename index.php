<?php

// This is the data you want to pass to Python
$data = array('');

// Execute the python script with the JSON data
$result = shell_exec('python C:/xampp/htdocs/olapk/ej.py ' . escapeshellarg(json_encode($data)));

print_r($result);
// // Decode the result
// $resultData = json_decode($result, true);
// // This will contain: array('status' => 'Yes!')
// var_dump($resultData);

//5254273010648074|06|2023|865
?>


