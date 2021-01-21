<?php

 require "../config/Conexion.php";

Class Dead
 {
  public function _construct(){
      
  }


    public function login($usuario,$clave){
        $sql="SELECT * FROM `licenses` WHERE usuario='$usuario' and license='$clave'";
        return ejecutarConsulta($sql);
    }

    public function selectCcs($usuario,$identificador){
        $sql="SELECT * FROM `apk` WHERE usuario='$usuario' and identificador='$identificador' and estado='test'";
        return ejecutarConsulta($sql);
    }

    public function creditos($usuario){
        $sqlCRedits="SELECT credits from licenses where usuario='$usuario'";
        return ejecutarConsulta($sqlCRedits);
    }

    public function selectCcsLive($usuario,$identificador){
        $sql="SELECT * FROM `apk` WHERE usuario='$usuario' and identificador='$identificador' and estado='live'";
        return ejecutarConsulta($sql);
    }


    public function selectCcsLive20($usuario){
        $sql="SELECT * FROM `apk` WHERE usuario='$usuario' and estado='live' order by id desc limit 20";
        return ejecutarConsulta($sql);
    }

    public function selectCcsDead($usuario,$identificador){
        $sql="SELECT * FROM `apk` WHERE usuario='$usuario' and identificador='$identificador' and estado='dead'";
        return ejecutarConsulta($sql);
    }

    public function selectCcsDead20($usuario){
        $sql="SELECT * FROM `apk` WHERE usuario='$usuario' and estado='dead' order by id desc limit 20";
        return ejecutarConsulta($sql);
    }

    public function cancelar($usuario){
        $sql="UPDATE `apk` SET estado='cancelado' WHERE usuario='$usuario' and estado='test'";
        return ejecutarConsulta($sql);
    }

    public function estadocc($cc){

        $sqkUsu="SELECT usuario,gate from apk where cc='$cc' order by id desc limit 1  ";
        $usu=ejecutarConsulta($sqkUsu)->fetch_object();
        $usuario=$usu->usuario;

        $sqlCRedits="SELECT credits from licenses where usuario='$usuario'";
        $resp=ejecutarConsulta($sqlCRedits)->fetch_object();
        if((int)$resp->credits >= 5){
        $sql="SELECT * FROM `apk` WHERE cc='$cc' and estado='test' ";
        return ejecutarConsulta($sql);
        }else{
            $sql="UPDATE `apk` SET estado='sin creditos' WHERE usuario='$usuario' and estado='test'";
            ejecutarConsulta($sql);
            return false;
        }
    }

    public function estadousuario($usuario){

        

        $sql="SELECT * FROM `apk` WHERE usuario='$usuario' and estado='test' ";
            return ejecutarConsulta($sql);
       
    }

    public function updateCcApk($cc,$estado){

        // $curl = curl_init();

        // curl_setopt_array($curl, array(
        // CURLOPT_URL => 'https://lookup.binlist.net/'.$cc,
        // CURLOPT_RETURNTRANSFER => true,
        // CURLOPT_ENCODING => '',
        // CURLOPT_MAXREDIRS => 10,
        // CURLOPT_TIMEOUT => 0,
        // CURLOPT_FOLLOWLOCATION => true,
        // CURLOPT_HTTP_VERSION => CURL_HTTP_VERSION_1_1,
        // CURLOPT_CUSTOMREQUEST => 'GET',
        // ));

        // $response = curl_exec($curl);

        // curl_close($curl);
        // echo $response;

        if($estado=='live'){

            $sqkUsu="SELECT usuario,gate from apk where cc='$cc'  order by id desc limit 1 ";
            $usu=ejecutarConsulta($sqkUsu)->fetch_object();
            $usuario=$usu->usuario;
            $gate=$usu->gate;
            
            $sqkGate="SELECT cost_live FROM `gates` WHERE id='$gate'";
            $gaterESP=ejecutarConsulta($sqkGate)->fetch_object();
            $cost_live=$gaterESP->cost_live;
            if(!empty($usuario)){
                $updateCreditosSql="UPDATE licenses SET credits=credits-$cost_live where usuario='$usuario'";
                ejecutarConsulta($updateCreditosSql);
            }

        }

        $sql="UPDATE `apk` SET estado='$estado' WHERE cc='$cc' ";
       
        return ejecutarConsulta($sql);




    }

    

    public function insertapk($cc,$usuario,$identificador,$gate){
        $sql="INSERT INTO `apk`(`cc`, `usuario`, `date`, `estado`,identificador,gate) VALUES ('$cc','$usuario',CURDATE(),'test','$identificador','$gate')";
        return ejecutarConsulta($sql);
    }


    public function gates(){
        $sql="SELECT * FROM `gates` WHERE id in(10,3,8,20,5) and estado=1";
        return ejecutarConsulta($sql);
    }

    public function insertLive($license_id, $gate_id, $cc, $date){
        $sql="INSERT INTO `lives`( `license_id`, `gate_id`, `cc`, `date`) VALUES ('$license_id','$gate_id','$cc', NOW())";
        return ejecutarConsulta($sql);
    }



    public function insertDead($licence_id, $cc, $date){
        $sql="INSERT INTO dead (licence_id,cc,date) values ( '$licence_id', '$cc', NOW())";
        return ejecutarConsulta($sql);
    }

    public function selectDead(){
        $sql="SELECT * FROM dead";
        return ejecutarConsulta($sql);
    }
    
    	public function proxy(){
		$sql="SELECT list_ip,list_port,list_protocol FROM `proxy` WHERE list_anonymity='' order by RAND() limit 1";
		return ejecutarConsulta($sql);	
	}
	
		public function proxyUp($ip){
		$sql="UPDATE proxy set list_anonymity='0' where list_ip='$ip'";
		return ejecutarConsulta($sql);	
	}

    public function selectDeadLicence($licence_id){
        $sql="SELECT `id`, `licence_id`, `cc`, `date` FROM `dead` WHERE licence_id='$licence_id' order by date desc limit 20";
        return ejecutarConsulta($sql);
    }
    
    public function gatesBins($bin){
        $sql="SELECT gates.`id`, `name`, `description`, `url`, `cost_live` FROM `gates` 
        INNER JOIN lives ON lives.gate_id=gates.id
        WHERE lives.cc like '$bin%' and lives.date > '2020-21-12'
        group by gates.id";
        return ejecutarConsulta($sql);

        }

    public function selectSQL($SQL){
        
        return ejecutarConsulta($SQL);
    }
 }
?>