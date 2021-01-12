<?php

// This is the data you want to pass to Python
$data = array('4168328963301630|01|2024|283','5523140001001057|01|2024|644','5111380100767442|06|2022|502');

// Execute the python script with the JSON data
$result = shell_exec('python C:/xampp/htdocs/olapk/chicos.py ' . escapeshellarg(json_encode($data)));

print_r($result);
// // Decode the result
// $resultData = json_decode($result, true);
// // This will contain: array('status' => 'Yes!')
// var_dump($resultData);
?>


