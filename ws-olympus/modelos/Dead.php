<?php

 require "../config/Conexion.php";

Class Dead
 {
  public function _construct(){
      
  }


    public function estadoCheker(){
        $sql="SELECT * FROM `config` where id=1 ";
        return ejecutarConsulta($sql);
    }

    public function updateIdNotification($token,$usuario){
        
        $sql="UPDATE licenses SET idNotificacion='$token' where usuario='$usuario' ";
        return ejecutarConsulta($sql);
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
        //$sql="SELECT * FROM `apk` WHERE usuario='$usuario' and identificador='$identificador' and estado='live'";
        $sql="SELECT apk.cc,apk.pais , (SELECT gates.name FROM gates where id=apk.gate) as gate FROM `apk` WHERE usuario='$usuario' and estado='live' and identificador='$identificador'";
        return ejecutarConsulta($sql);
    }


    public function selectCcsLive20($usuario){
        $sql="SELECT apk.cc,apk.pais , (SELECT gates.name FROM gates where id=apk.gate) as gate FROM `apk` WHERE usuario='$usuario' and estado='live' order by id desc limit 20";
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
        if((int)$resp->credits >= 10){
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

        $pais="";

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

            //##PAIS DE LA CC ##///

            $porciones = explode("|", $cc);
            $curl = curl_init();

            curl_setopt_array($curl, array(
            CURLOPT_URL => 'https://lookup.binlist.net/'.$porciones[0],
            CURLOPT_RETURNTRANSFER => true,
            CURLOPT_ENCODING => '',
            CURLOPT_MAXREDIRS => 10,
            CURLOPT_TIMEOUT => 0,
            CURLOPT_FOLLOWLOCATION => true,
            CURLOPT_HTTP_VERSION => CURL_HTTP_VERSION_1_1,
            CURLOPT_CUSTOMREQUEST => 'GET',
            ));

            $response = curl_exec($curl);

            curl_close($curl);
            $response=json_decode($response);

            if(empty($response->country->name)){
                $pais= "DESCONOCIDO";
            }else{
                $pais=$response->country->name;
            }

            $this->enviarNoti($usuario,$pais,$cc);

            $insert="INSERT INTO `lives`(`cc`, `pais`, `usuario`, `gate`, `date`) 
            VALUES ('$cc','$pais','$usuario','$gate',NOW())";
            ejecutarConsulta($insert);

        }

        $sql="UPDATE `apk` SET estado='$estado', pais='$pais' WHERE cc='$cc' ";
       
        return ejecutarConsulta($sql);
    }

    

    public function insertapk($cc,$usuario,$identificador,$gate){
        $sql="INSERT INTO `apk`(`cc`, `usuario`, `date`, `estado`,identificador,gate) VALUES ('$cc','$usuario',NOW(),'test','$identificador','$gate')";
        return ejecutarConsulta($sql);
    }


    public function gates(){
        $sql="SELECT `id`, `name`, `description`, `cost_live`, `estado`, ip FROM `gates` WHERE id in(10,3,8,20,5,11,13,9,18) and estado=1";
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

    public function enviarNoti($usuario,$pais,$cc){

        $sql="SELECT idNotificacion FROM `licenses` WHERE usuario='$usuario'";
        $resp=ejecutarConsulta($sql)->fetch_object();

        if(!empty($resp)){
            if($resp->idNotificacion !=""){

                $content = array(
                    "en" => $cc.'- LIVE -'.$pais
                    );
                  
            
                    $headings=["en" => "OLYMPUS CHEKER"];
            
                    //$subtitle=["en" => "438108500XXXX LIVE - ECUADOR"];
                
                $fields = array(
                    'app_id' => "9f0eb4af-4549-4be3-aecb-c13d4d60bcb5",
                    'include_player_ids' => array("ab6f8bcd-4c1d-473c-8b41-a6860d011f3a",$resp->idNotificacion),
                    'data' => array("foo" => "bar"),
                    'contents' => $content,
                    'headings'=> $headings
                    //'subtitle'=>$subtitle
                );
                
                $fields = json_encode($fields);
                // print("\nJSON sent:\n");
                // print($fields);
                
                $ch = curl_init();
                curl_setopt($ch, CURLOPT_URL, "https://onesignal.com/api/v1/notifications");
                curl_setopt($ch, CURLOPT_HTTPHEADER, array('Content-Type: application/json; charset=utf-8',
                                                           'Authorization: Basic NjVjOGZiZDgtMzY0NC00ZjFlLTk1NmUtMTA4YmViMTU4ZWJh'));
                curl_setopt($ch, CURLOPT_RETURNTRANSFER, TRUE);
                curl_setopt($ch, CURLOPT_HEADER, FALSE);
                curl_setopt($ch, CURLOPT_POST, TRUE);
                curl_setopt($ch, CURLOPT_POSTFIELDS, $fields);
                curl_setopt($ch, CURLOPT_SSL_VERIFYPEER, FALSE);
        
                $response = curl_exec($ch);
                curl_close($ch);
                
                return $response;

            }
        }
        
           
    }
}
 
?>