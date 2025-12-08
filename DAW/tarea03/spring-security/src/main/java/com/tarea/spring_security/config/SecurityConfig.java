package com.tarea.spring_security.config;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity;

import org.springframework.security.web.SecurityFilterChain;
import org.springframework.security.config.Customizer;

@Configuration
@EnableWebSecurity
public class SecurityConfig {

	@Bean
	public SecurityFilterChain securityFilterChain(HttpSecurity htpp) throws Exception {
		return	
		htpp.authorizeHttpRequests( auth -> 
			auth.requestMatchers("/inicio", "/publico/**").permitAll()
			.requestMatchers("/h2-console/**").permitAll()
			
			.requestMatchers("/admin").hasRole("ADMIN")
			
			.requestMatchers("/user").hasRole("USER")
			
			.anyRequest().authenticated()
			
		)// 2. Desactivar CSRF solo para la consola H2
		.csrf(csrf -> csrf.ignoringRequestMatchers("/h2-console/**"))
		// 3. Permitir que se use en Frames (necesario para H2)
		.headers(headers -> headers.frameOptions(frame -> frame.sameOrigin()))
		
		
		.formLogin(Customizer.withDefaults())
        .build();
	}
	
	


}
