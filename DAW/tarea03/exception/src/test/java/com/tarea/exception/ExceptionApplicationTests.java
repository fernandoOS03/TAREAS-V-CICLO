package com.tarea.exception;

import static org.junit.jupiter.api.Assertions.assertThrows;

import org.junit.jupiter.api.Test;
import org.springframework.boot.test.context.SpringBootTest;

//@SpringBootTest
class ExceptionApplicationTests {

	

	@Test
	void unchecked() {		
		try {			
			throw new RuntimeException("error inesperado!!");
		}catch (Exception e) {
			System.out.println("Error atrapado");
		}	
	}
	
	
	@Test
	void checked() throws Exception {
		assertThrows(Exception.class, () -> {
			throw new Exception("Error verificado");
		}
	);
		
	}
	
	


}
