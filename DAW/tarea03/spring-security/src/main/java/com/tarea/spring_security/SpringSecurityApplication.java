package com.tarea.spring_security;

import org.springframework.boot.CommandLineRunner;
import org.springframework.boot.SpringApplication;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.context.annotation.Bean;

import com.tarea.spring_security.model.Usuario;
import com.tarea.spring_security.repository.UserRepository;

@SpringBootApplication
public class SpringSecurityApplication {

	public static void main(String[] args) {
		SpringApplication.run(SpringSecurityApplication.class, args);
	}
	
	@Bean
	public CommandLineRunner initData (UserRepository userRepository) {
		return args -> {
			// Crear usuario PEPE
            Usuario pepe = new Usuario();
            pepe.setUserName("fernando");
            pepe.setPassword("{noop}1234");
            pepe.setRole("USER");
            userRepository.save(pepe);

            // Crear usuario ADMIN
            Usuario admin = new Usuario();
            admin.setUserName("admin");
            admin.setPassword("{noop}admin123");
            admin.setRole("ADMIN");
            userRepository.save(admin);
            
            System.out.println("Usuarios creados en la Base de Datos H2");
		};
	}

}
